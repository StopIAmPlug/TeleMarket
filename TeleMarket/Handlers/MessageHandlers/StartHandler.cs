using Telegram.Bot;
using Telegram.Bot.Types;
using TeleMarket.Keyboards;
using TeleMarket.Services;

namespace TeleMarket.Handlers.MessageHandlers
{
    public class StartHandler : BaseHandler
    {
        // Измените параметр на UserService вместо IUserService
        public StartHandler(ITelegramBotClient botClient, UserService userService)
            : base(botClient, userService) { }

        public async Task HandleStartAsync(Message message)
        {
            await EnsureUserExistsAsync(message);

            var user = await _userService.GetOrCreateUserAsync(
                message.From!.Id,
                message.From.Username,
                message.From.FirstName
            );

            var keyboard = MainKeyboards.GetMainMenuKeyboard(user.Role);

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "Добро пожаловать в TeleMarket! 🛍️\n\nВыберите действие:",
                replyMarkup: keyboard
            );
        }
    }
}