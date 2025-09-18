using Telegram.Bot;
using Telegram.Bot.Types;
using TeleMarket.Services;

namespace TeleMarket.Handlers
{
    public abstract class BaseHandler
    {
        protected readonly ITelegramBotClient _botClient;
        protected readonly UserService _userService;

        // Измените параметр на UserService вместо IUserService
        protected BaseHandler(ITelegramBotClient botClient, UserService userService)
        {
            _botClient = botClient;
            _userService = userService;
        }

        protected virtual async Task EnsureUserExistsAsync(Message message)
        {
            await _userService.GetOrCreateUserAsync(
                message.From!.Id,
                message.From.Username,
                message.From.FirstName
            );
        }

        protected virtual async Task EnsureUserExistsAsync(CallbackQuery callbackQuery)
        {
            await _userService.GetOrCreateUserAsync(
                callbackQuery.From.Id,
                callbackQuery.From.Username,
                callbackQuery.From.FirstName
            );
        }
    }
}