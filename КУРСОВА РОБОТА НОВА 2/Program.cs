using йспянбю_пнанрю_мнбю_2.Services;
using йспянбю_пнанрю_мнбю_2.Storage;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);

//пе╙ярпюж╡ъ яепб╡я╡б 
builder.Services.AddHttpClient<GoogleBooksService>();
builder.Services.AddScoped<LibraryStorageService>();

//о╡дйкчвеммъ дн POSTGRESQL 
string connectionString = "Host=localhost;Port=5432;Database=LibraryBotDb;Username=postgres;Password=1234;";
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// гюосяй анрю 
var botToken = "8704174217:AAFKuovEMt2htk-Hsoa4qQSiHtDCqh93IVo";
var botClient = new TelegramBotClient(botToken);
var botService = new TelegramBotService(botClient, app.Services);

var cts = new CancellationTokenSource();
botClient.StartReceiving(
    updateHandler: async (client, update, ct) => await botService.HandleUpdateAsync(update),
    errorHandler: async (client, ex, ct) => Console.WriteLine(ex.ToString()),
    receiverOptions: new Telegram.Bot.Polling.ReceiverOptions { AllowedUpdates = { } },
    cancellationToken: cts.Token
);

Console.WriteLine("аНР ГЮОСЫЕМН!");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();


