using Telegram.Bot;
using Telegram.Bot.Types;
using TeleMarket.Keyboards;
using TeleMarket.Services;

namespace TeleMarket.Handlers.CallbackHandlers
{
    public class ShopCallbackHandler
    {
        private readonly ITelegramBotClient _botClient;
        private readonly UserService _userService;
        private readonly ShopService _shopService;
        private readonly StateService _stateService;

        public ShopCallbackHandler(ITelegramBotClient botClient, UserService userService,
                                 ShopService shopService, StateService stateService)
        {
            _botClient = botClient;
            _userService = userService;
            _shopService = shopService;
            _stateService = stateService;
        }

        public async Task HandleCallbackAsync(CallbackQuery callbackQuery)
        {
            var data = callbackQuery.Data;
            var userId = callbackQuery.From.Id;

            if (data.StartsWith("create_shop"))
            {
                await HandleCreateShopAsync(callbackQuery);
            }
            else if (data.StartsWith("my_shops"))
            {
                await HandleMyShopsAsync(callbackQuery);
            }
            else if (data.StartsWith("shop_"))
            {
                await HandleShopActionsAsync(callbackQuery);
            }

            await _botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
        }

        private async Task HandleCreateShopAsync(CallbackQuery callbackQuery)
        {
            var user = await _userService.GetOrCreateUserAsync(
                callbackQuery.From.Id,
                callbackQuery.From.Username,
                callbackQuery.From.FirstName
            );

            if (!await _userService.CanCreateShopAsync(user.Id))
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.Message!.Chat.Id,
                    text: "❌ Вы не можете создать магазин. Обратитесь к администратору."
                );
                return;
            }

            _stateService.SetState(user.Id,  Core.Enums.UserStateType.CreatingShop);

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.Message!.Chat.Id,
                text: "🏪 Создание магазина\n\nВведите название магазина:",
                replyMarkup: ShopKeyboards.GetShopCreationKeyboard()
            );
        }

        private async Task HandleMyShopsAsync(CallbackQuery callbackQuery)
        {
            var user = await _userService.GetOrCreateUserAsync(
                callbackQuery.From.Id,
                callbackQuery.From.Username,
                callbackQuery.From.FirstName
            );

            var shops = await _shopService.GetUserShopsAsync(user.Id);

            if (shops.Count == 0)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.Message!.Chat.Id,
                    text: "📭 У вас нет магазинов.\n\nСоздайте первый магазин:",
                    replyMarkup: ShopKeyboards.GetShopManagementKeyboard()
                );
                return;
            }

            var messageText = "🏪 Ваши магазины:\n\n";
            foreach (var shop in shops)
            {
                messageText += $"🔹 {shop.Name} ({shop.Status})\n";
            }

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.Message!.Chat.Id,
                text: messageText,
                replyMarkup: ShopKeyboards.GetShopManagementKeyboard()
            );
        }

        private async Task HandleShopActionsAsync(CallbackQuery callbackQuery)
        {
            // Обработка действий с конкретным магазином
            var parts = callbackQuery.Data.Split('_');
            if (parts.Length > 1 && int.TryParse(parts[1], out int shopId))
            {
                var shop = await _shopService.GetShopByIdAsync(shopId);
                if (shop != null)
                {
                    await _botClient.SendTextMessageAsync(
                        chatId: callbackQuery.Message!.Chat.Id,
                        text: $"🏪 Магазин: {shop.Name}\n\nСтатус: {shop.Status}\nБаланс: {shop.Balance} руб.",
                        replyMarkup: ShopKeyboards.GetShopActionsKeyboard(shopId)
                    );
                }
            }
        }
    }
}