using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using LibraryTelegramBot.Models;
using LibraryTelegramBot.Storage;

namespace КУРСОВА_РОБОТА_НОВА_2.Services;
{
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

            if (update.CallbackQuery is { } callbackQuery)
            {
                await HandleCallbackQueryAsync(callbackQuery, googleService, storageService);
                return;
            }

            if (update.Message is { Text: { } text } message)
            {
                await HandleTextMessageAsync(message, text, googleService, storageService);
            }
        }

        // --- ОБРОБКА КНОПОК ---
        private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery, GoogleBooksService googleService, LibraryStorageService storageService)
        {
            var data = callbackQuery.Data ?? "";
            var chatId = callbackQuery.Message!.Chat.Id;
            var messageId = callbackQuery.Message.MessageId;

            if (data.StartsWith("add_"))
            {
                // ... (тут буде код з минулого повідомлення для додавання книги)
            }
            else if (data.StartsWith("del_"))
            {
                // ... (код для видалення)
            }
            // і так далі для всіх кнопок... (я вставлю повний код в кінці)
        }

        // --- ОБРОБКА ТЕКСТУ ---
        private async Task HandleTextMessageAsync(Message message, string text, GoogleBooksService googleService, LibraryStorageService storageService)
        {
            var chatId = message.Chat.Id;

            if (text == "/start")
            {
                // ... (код для старту)
            }
            // ... (обробка інших текстових команд і станів)
        }
    }
}
