using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Enums;
using КУРСОВА_РОБОТА_НОВА_2.Models;
using КУРСОВА_РОБОТА_НОВА_2.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace КУРСОВА_РОБОТА_НОВА_2.Services;

public class TelegramBotService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IServiceProvider _serviceProvider;

    private static readonly Dictionary<long, string> _userStates = new();

    public TelegramBotService(ITelegramBotClient botClient, IServiceProvider serviceProvider)
    {
        _botClient = botClient;
        _serviceProvider = serviceProvider;
    }

    public async Task HandleUpdateAsync(Update update)
    {
        using var scope = _serviceProvider.CreateScope();
        var googleService = scope.ServiceProvider.GetRequiredService<GoogleBooksService>();
        var storageService = scope.ServiceProvider.GetRequiredService<LibraryStorageService>();


        //ОБРОБКА КНОПОК (CALLBACK)
        if (update.CallbackQuery is { } callbackQuery)
        {
            var data = callbackQuery.Data ?? "";
            var chatId = callbackQuery.Message!.Chat.Id;
            var messageId = callbackQuery.Message.MessageId;

            if (data.StartsWith("add_"))
            {
                var bookTitle = data.Substring(4);
                await _botClient.AnswerCallbackQuery(callbackQuery.Id, "Зберігаю... ⏳");
                var results = await googleService.SearchBooksAsync(bookTitle);
                var book = results.FirstOrDefault();
                if (book != null)
                {
                    await storageService.SaveBookAsync(new UserBook
                    {
                        ChatId = chatId, // Прив'язуємо книгу до людини
                        Title = book.Title,
                        Authors = book.Authors,
                        ImageUrl = book.ImageUrl
                    });
                    await _botClient.SendMessage(chatId, $"✅ Книгу <b>\"{book.Title}\"</b> додано!", parseMode: ParseMode.Html);
                }
            }
            else if (data.StartsWith("del_"))
            {
                await storageService.DeleteBookAsync(data.Substring(4));
                await _botClient.AnswerCallbackQuery(callbackQuery.Id, "🗑 Видалено!");
                try { await _botClient.DeleteMessage(chatId, messageId); } catch { }
            }
            else if (data.StartsWith("status_"))
            {
                var bookId = data.Substring(7);
                var keyboard = new InlineKeyboardMarkup(new[] {
                    new[] { InlineKeyboardButton.WithCallbackData("⏳ В планах", $"stat_{bookId}_⏳ В планах") },
                    new[] { InlineKeyboardButton.WithCallbackData("📖 Читаю", $"stat_{bookId}_📖 Читаю") },
                    new[] { InlineKeyboardButton.WithCallbackData("✅ Прочитано", $"stat_{bookId}_✅ Прочитано") }
                });
                await _botClient.EditMessageReplyMarkup(chatId, messageId, replyMarkup: keyboard);
            }
            else if (data.StartsWith("stat_"))
            {
                var parts = data.Split('_');
                var books = await storageService.GetUserBooksAsync(chatId);
                var b = books.FirstOrDefault(x => x.Id == parts[1]);
                if (b != null) { b.Status = parts[2]; await storageService.UpdateBookAsync(b); }
                await _botClient.AnswerCallbackQuery(callbackQuery.Id, "Статус змінено!");
                await _botClient.SendMessage(chatId, $"✅ Статус оновлено на {parts[2]}");
            }
            else if (data.StartsWith("rate_"))
            {
                var bookId = data.Substring(5);
                _userStates[chatId] = $"WaitRate_{bookId}";
                await _botClient.SendMessage(chatId, "Введіть оцінку від 1 до 10 ⭐:");
                await _botClient.AnswerCallbackQuery(callbackQuery.Id);
            }
            else if (data.StartsWith("comment_"))
            {
                var bookId = data.Substring(8);
                _userStates[chatId] = $"WaitComment_{bookId}";
                await _botClient.SendMessage(chatId, "Напишіть ваш відгук про книгу 💬:");
                await _botClient.AnswerCallbackQuery(callbackQuery.Id);
            }
            return;
        }

        //ОБРОБКА ПОВІДОМЛЕНЬ 
        if (update.Message is { Text: { } text } message)
        {
            var chatId = message.Chat.Id;

            if (text == "/start")
            {
                _userStates[chatId] = "Normal";
                string welcome = "Привіт! Я твій персональний <b>Бот-Бібліотекар</b> 😎📚\n\n" +
                                 "Я допоможу тобі організувати твоє читання та створити власну колекцію книг. " +
                                 "<b>Ось що я вмію:</b>\n\n" +
                                 "🔍 <b>Пошук:</b> Знайду будь-яку книгу за назвою або автором.\n" +
                                 "📚 <b>Бібліотека:</b> Збережу твої книги в персональну базу даних.\n" +
                                 "🔄 <b>Трекінг:</b> Допоможу відстежувати статуси твого читання.\n" +
                                 "⭐ <b>Відгуки:</b> Ти можеш ставити оцінки та писати коментарі.\n\n" +
                                 "<i>Обери дію в меню нижче, щоб розпочати!</i> 👇";

                var menu = new ReplyKeyboardMarkup(new[] { new KeyboardButton[] { "🔍 Пошук", "📚 Бібліотека" } }) { ResizeKeyboard = true };
                await _botClient.SendMessage(chatId, welcome, parseMode: ParseMode.Html, replyMarkup: menu);
            }
            else if (text == "🔍 Пошук")
            {
                _userStates[chatId] = "WaitSearch";
                await _botClient.SendMessage(chatId, "📌 Введіть назву книги або автора:");
            }
            else if (text == "📚 Бібліотека")
            {
                _userStates[chatId] = "Normal";
                var books = await storageService.GetUserBooksAsync(chatId);
                if (!books.Any()) { await _botClient.SendMessage(chatId, "Твоя бібліотека порожня 🤔"); return; }

                foreach (var b in books)
                {
                    var rating = b.Rating.HasValue ? $"{b.Rating}/10 ⭐" : "немає";
                    var comment = string.IsNullOrEmpty(b.Comment) ? "" : $"\n\n💬 <b>Відгук:</b>\n<i>{b.Comment}</i>";
                    var card = $"📖 <b>{b.Title}</b>\n✍️ {b.Authors}\n📊 Статус: {b.Status}\n⭐ Оцінка: {rating}{comment}";

                    var kb = new InlineKeyboardMarkup(new[] {
                        new[] { InlineKeyboardButton.WithCallbackData("🔄 Статус", $"status_{b.Id}"), InlineKeyboardButton.WithCallbackData("⭐ Оцінити", $"rate_{b.Id}") },
                        new[] { InlineKeyboardButton.WithCallbackData("📝 Відгук", $"comment_{b.Id}"), InlineKeyboardButton.WithCallbackData("🗑 Видалити", $"del_{b.Id}") }
                    });
                    await _botClient.SendMessage(chatId, card, parseMode: ParseMode.Html, replyMarkup: kb);
                }
            }
            //ЛОГІКА ОЧІКУВАННЯ ВВОДУ (СТАНИ)
            else if (_userStates.TryGetValue(chatId, out var state))
            {
                if (state == "WaitSearch")
                {
                    await _botClient.SendMessage(chatId, "Шукаю найкращі варіанти... ⏳");
                    var results = await googleService.SearchBooksAsync(text);
                    var b = results.FirstOrDefault();

                    if (b != null)
                    {
                        var shortTitle = b.Title.Length > 25 ? b.Title.Substring(0, 25) : b.Title;

                        // Перевіряємо, чи є посилання від Google. Якщо немає - даємо загальне посилання на Google Books
                        var bookUrl = string.IsNullOrEmpty(b.PreviewLink) ? "https://books.google.com" : b.PreviewLink;

                        // Створюємо ДВІ кнопки в стовпчик
                        var kb = new InlineKeyboardMarkup(new[] {
                            new[] { InlineKeyboardButton.WithUrl("📖 Читати на Google Books", bookUrl) },
                            new[] { InlineKeyboardButton.WithCallbackData("➕ Додати в бібліотеку", $"add_{shortTitle}") }
                        });

                        string caption = $"📚 <b>{b.Title}</b>\n✍️ <i>{b.Authors}</i>";

                        if (!string.IsNullOrEmpty(b.ImageUrl))
                            await _botClient.SendPhoto(chatId, InputFile.FromUri(b.ImageUrl), caption: caption, parseMode: ParseMode.Html, replyMarkup: kb);
                        else
                            await _botClient.SendMessage(chatId, caption, parseMode: ParseMode.Html, replyMarkup: kb);
                    }
                    else await _botClient.SendMessage(chatId, "На жаль, нічого не знайдено 😢\nСпробуйте змінити назву або автора.");
                }
                else if (state.StartsWith("WaitRate_"))
                {
                    var bookId = state.Split('_')[1];
                    if (int.TryParse(text, out int r) && r >= 1 && r <= 10)
                    {
                        var books = await storageService.GetUserBooksAsync(chatId);
                        var b = books.FirstOrDefault(x => x.Id == bookId);
                        if (b != null) { b.Rating = r; await storageService.UpdateBookAsync(b); }
                        await _botClient.SendMessage(chatId, "✅ Оцінку збережено!");
                    }
                    else await _botClient.SendMessage(chatId, "❌ Введіть число від 1 до 10.");
                }
                else if (state.StartsWith("WaitComment_"))
                {
                    var bookId = state.Split('_')[1];
                    var books = await storageService.GetUserBooksAsync(chatId);
                    var b = books.FirstOrDefault(x => x.Id == bookId);
                    if (b != null) { b.Comment = text; await storageService.UpdateBookAsync(b); }
                    await _botClient.SendMessage(chatId, "✅ Відгук збережено!");
                }
                _userStates[chatId] = "Normal";
            }
            else
            {
                await _botClient.SendMessage(chatId, "Скористайтеся кнопками меню 👇");
            }
        }
    }
}




