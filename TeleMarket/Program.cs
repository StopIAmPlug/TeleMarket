using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TeleMarket.Data;
using TeleMarket.Handlers.CallbackHandlers;
using TeleMarket.Handlers.MessageHandlers;
using TeleMarket.Services;

namespace TeleMarket
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Конфигурация
                    var botToken = context.Configuration["BotConfiguration:BotToken"];
                    services.Configure<BotConfiguration>(options =>
                        options.BotToken = botToken ?? throw new ArgumentNullException("BotToken is required"));

                    // База данных
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseSqlite(context.Configuration.GetConnectionString("DefaultConnection")));

                    // Сервисы
                    services.AddScoped<UserService>();
                    services.AddScoped<ShopService>();
                    services.AddScoped<ProductService>();
                    services.AddScoped<OrderService>();
                    services.AddScoped<BranchService>();
                    services.AddSingleton<StateService>();
                    services.AddScoped<AdminService>();
                    services.AddScoped<CallbackHandler>();
                    services.AddScoped<ModerationService>();
                    // Обработчики сообщений
                    services.AddScoped<StartHandler>();
                    services.AddScoped<TextMessageHandler>();
                    services.AddScoped<TextMessageHandler>();
                  //  services.AddScoped<UserStateHandler>();
                    // Обработчики callback-ов
                    services.AddScoped<ShopCallbackHandler>();

                    // HttpClient для Telegram Bot
                    services.AddHttpClient("telegram_bot_client")
                        .AddTypedClient<ITelegramBotClient>((httpClient, sp) =>
                        {
                            var botConfig = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<BotConfiguration>>().Value;
                            return new TelegramBotClient(botConfig.BotToken, httpClient);
                        });

                    // Фоновый сервис
                    services.AddHostedService<BotBackgroundService>();

                    // Логирование
                    services.AddLogging(configure => configure.AddConsole());
                })
                .Build();

            // Инициализация базы данных
            using var scope = host.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.EnsureCreatedAsync();

            await host.RunAsync();
        }
    }

    public class BotConfiguration
    {
        public string BotToken { get; set; } = string.Empty;
    }

    public class BotBackgroundService : BackgroundService
    {
        private readonly ITelegramBotClient _botClient;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BotBackgroundService> _logger;

        public BotBackgroundService(
            ITelegramBotClient botClient,
            IServiceProvider serviceProvider,
            ILogger<BotBackgroundService> logger)
        {
            _botClient = botClient;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var me = await _botClient.GetMeAsync(cancellationToken: stoppingToken);
            _logger.LogInformation("Бот запущен: @{Username}", me.Username);

            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery }
            };

            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                pollingErrorHandler: HandlePollingErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: stoppingToken
            );
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();

            try
            {
                if (update.Message is { } message)
                {
                    await HandleMessageAsync(message, scope);
                }
                else if (update.CallbackQuery is { } callbackQuery)
                {
                    await HandleCallbackQueryAsync(callbackQuery, scope);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обработке обновления");
            }
        }

        private async Task HandleMessageAsync(Message message, IServiceScope scope)
        {
            var startHandler = scope.ServiceProvider.GetRequiredService<StartHandler>();
            var textHandler = scope.ServiceProvider.GetRequiredService<TextMessageHandler>();

            if (message.Text == "/start")
            {
                await startHandler.HandleStartAsync(message);
            }
            else if (!string.IsNullOrEmpty(message.Text))
            {
                await textHandler.HandleTextMessageAsync(message);
            }
        }

        private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery, IServiceScope scope)
        {
            var callbackHandler = scope.ServiceProvider.GetRequiredService<CallbackHandler>();
            await callbackHandler.HandleCallbackAsync(callbackQuery);
        }

        private Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Ошибка polling");
            return Task.CompletedTask;
        }
    }
}