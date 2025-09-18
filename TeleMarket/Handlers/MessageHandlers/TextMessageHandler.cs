using Telegram.Bot;
using Telegram.Bot.Types;
using TeleMarket.Core.Entities;
using TeleMarket.Core.Enums;
using TeleMarket.Keyboards;
using TeleMarket.Services;

namespace TeleMarket.Handlers.MessageHandlers
{
    public class TextMessageHandler
    {
        private readonly ITelegramBotClient _botClient;
        private readonly UserService _userService;
        private readonly ShopService _shopService;
        private readonly ProductService _productService;
        private readonly AdminService _adminService;
        private readonly StateService _stateService;

        public TextMessageHandler(ITelegramBotClient botClient, UserService userService,
                                ShopService shopService, ProductService productService,
                                AdminService adminService, StateService stateService)
        {
            _botClient = botClient;
            _userService = userService;
            _shopService = shopService;
            _productService = productService;
            _adminService = adminService;
            _stateService = stateService;
        }

        public async Task HandleTextMessageAsync(Message message)
        {
            if (message.From == null) return;

            await _userService.GetOrCreateUserAsync(
                message.From.Id,
                message.From.Username,
                message.From.FirstName
            );

            var userId = message.From.Id;
            var state = _stateService.GetState(userId);

            // Если пользователь в состоянии
            if (state != null && state.State != UserStateType.None)
            {
                await HandleUserStateAsync(message, state);
                return;
            }

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null) return;

            switch (message.Text)
            {
                case "🛒 Каталог магазинов":
                    await HandleCatalogAsync(message, user);
                    break;
                case "🔍 Поиск товаров":
                    await HandleSearchAsync(message, user);
                    break;
                case "👤 Профиль":
                    await HandleProfileAsync(message, user);
                    break;
                case "❓ Помощь":
                    await HandleHelpAsync(message, user);
                    break;
                case "📞 Контакты":
                    await HandleContactsAsync(message, user);
                    break;
                case "🏪 Мои магазины":
                    await HandleMyShopsAsync(message, user);
                    break;
                case "📊 Статистика":
                    await HandleStatisticsAsync(message, user);
                    break;
                case "👑 Админ панель":
                    await HandleAdminPanelAsync(message, user);
                    break;
                case "⚡ Модерация":
                    await HandleModerationAsync(message, user);
                    break;
                default:
                    await HandleUnknownCommandAsync(message, user);
                    break;
            }
        }

        private async Task HandleUserStateAsync(Message message, UserState state)
        {
            var userId = message.From!.Id;

            switch (state.State)
            {
                case UserStateType.CreatingShop:
                    await HandleShopCreationStateAsync(message, state);
                    break;
                case UserStateType.SearchingProducts:
                    await HandleSearchStateAsync(message);
                    break;
                case UserStateType.CreatingBroadcast:
                    await HandleBroadcastCreationStateAsync(message, state);
                    break;
                default:
                    _stateService.ClearState(userId);
                    await _botClient.SendTextMessageAsync(
                        chatId: message.Chat.Id,
                        text: "❌ Неизвестное состояние.",
                        replyMarkup: MainKeyboards.GetMainMenuKeyboard((await _userService.GetUserByIdAsync(userId))!.Role)
                    );
                    break;
            }
        }

        private async Task HandleBroadcastCreationStateAsync(Message message, UserState state)
        {
            var userId = message.From!.Id;
            var broadcastType = state.Data["broadcast_type"].ToString();

            if (broadcastType == "text")
            {
                var success = await _adminService.SendBroadcastToAllUsersAsync(message.Text!);

                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: success ?
                        "✅ Рассылка отправлена всем пользователям!" :
                        "❌ Ошибка при отправке рассылки",
                    replyMarkup: MainKeyboards.GetAdminPanelKeyboard()
                );
            }

            _stateService.ClearState(userId);
        }
        private async Task HandleModerationAsync(Message message, Core.Entities.User user)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "❌ У вас нет прав модератора.",
                    replyMarkup: MainKeyboards.GetMainMenuKeyboard(user.Role)
                );
                return;
            }

            var pendingCount = await _shopService.GetShopsByStatusAsync(ShopStatus.Pending);

            var modText = $"⚡ Панель модерации\n\n" +
                         $"⏳ Ожидают проверки: {pendingCount.Count} магазинов\n\n" +
                         $"Выберите действие:";

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: modText,
                replyMarkup: ModerationKeyboards.GetModerationMainKeyboard()
            );
        }

        private async Task HandleShopCreationStateAsync(Message message, UserState state)
        {
            var userId = message.From!.Id;
            var step = state.Data.ContainsKey("step") ? (int)state.Data["step"] : 1;

            switch (step)
            {
                case 1:
                    _stateService.UpdateStateData(userId, "name", message.Text!);
                    _stateService.UpdateStateData(userId, "step", 2);

                    await _botClient.SendTextMessageAsync(
                        chatId: message.Chat.Id,
                        text: "📝 Введите описание магазина:",
                        replyMarkup: ShopKeyboards.GetShopCreationKeyboard()
                    );
                    break;

                case 2:
                    _stateService.UpdateStateData(userId, "description", message.Text!);
                    _stateService.UpdateStateData(userId, "step", 3);

                    await _botClient.SendTextMessageAsync(
                        chatId: message.Chat.Id,
                        text: "📞 Введите контакты магазина:",
                        replyMarkup: ShopKeyboards.GetShopCreationKeyboard()
                    );
                    break;

                case 3:
                    var name = state.Data["name"].ToString()!;
                    var description = state.Data["description"].ToString()!;
                    var contacts = message.Text!;

                    var shop = await _shopService.CreateShopAsync(userId, name, description, contacts);

                    if (shop != null)
                    {
                        await _botClient.SendTextMessageAsync(
                            chatId: message.Chat.Id,
                            text: $"✅ Магазин \"{name}\" создан и отправлен на модерацию!",
                            replyMarkup: MainKeyboards.GetMainMenuKeyboard((await _userService.GetUserByIdAsync(userId))!.Role)
                        );
                    }
                    else
                    {
                        await _botClient.SendTextMessageAsync(
                            chatId: message.Chat.Id,
                            text: "❌ Ошибка при создании магазина",
                            replyMarkup: MainKeyboards.GetMainMenuKeyboard((await _userService.GetUserByIdAsync(userId))!.Role)
                        );
                    }

                    _stateService.ClearState(userId);
                    break;
            }
        }

        private async Task HandleSearchStateAsync(Message message)
        {
            var searchTerm = message.Text;
            if (string.IsNullOrEmpty(searchTerm))
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "❌ Введите поисковый запрос",
                    replyMarkup: MainKeyboards.GetMainMenuKeyboard((await _userService.GetUserByIdAsync(message.From!.Id))!.Role)
                );
                return;
            }

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: $"🔍 Поиск товаров по запросу: {searchTerm}\n\nФункция поиска в разработке...",
                replyMarkup: MainKeyboards.GetMainMenuKeyboard((await _userService.GetUserByIdAsync(message.From!.Id))!.Role)
            );

            _stateService.ClearState(message.From.Id);
        }

        private async Task HandleProfileAsync(Message message, Core.Entities.User user)
        {
            var shopsCount = await _userService.GetUserShopCountAsync(user.Id);
            var ordersCount = await _userService.GetUserOrderCountAsync(user.Id);

            var profileText = $"👤 Ваш профиль:\n\n" +
                             $"🆔 ID: {user.Id}\n" +
                             $"👤 Имя: {user.FirstName}\n" +
                             $"📛 Username: @{user.Username ?? "не указан"}\n" +
                             $"⭐ Репутация: {user.Reputation}/5\n"+
                             $"🛒 Заказов: {ordersCount}\n" +
                             $"📅 Регистрация: {user.CreatedAt:dd.MM.yyyy}";

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: profileText,
                replyMarkup: MainKeyboards.GetProfileKeyboard()
            );
        }

        private async Task HandleHelpAsync(Message message, Core.Entities.User user)
        {
            var helpText = "❓ Помощь по TeleMarket\n\n" +
                          "Выберите раздел помощи:";

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: helpText,
                replyMarkup: MainKeyboards.GetHelpKeyboard()
            );
        }

        private async Task HandleContactsAsync(Message message, Core.Entities.User user)
        {
            var contactsText = "📞 Контакты поддержки\n\n" +
                              "• 📞 Телеграм: @your_support\n" +
                              "• 📧 Email: support@telemarket.com\n" +
                              "• 🕒 Время работы: 24/7\n\n" +
                              "Свяжитесь с нами по любым вопросам!";

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: contactsText,
                replyMarkup: MainKeyboards.GetContactsKeyboard()
            );
        }

        private async Task HandleCatalogAsync(Message message, Core.Entities.User user)
        {
            var shops = await _shopService.GetApprovedShopsAsync();

            if (shops.Count == 0)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "📭 Пока нет доступных магазинов."
                );
                return;
            }

            var messageText = "🏪 Доступные магазины:\n\n";
            foreach (var shop in shops.Take(5))
            {
                messageText += $"🔹 {shop.Name}\n";
                messageText += $"📞 {shop.Contacts}\n\n";
            }

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: messageText,
                replyMarkup: MainKeyboards.GetBackToMainMenuKeyboard()
            );
        }

        private async Task HandleSearchAsync(Message message, Core.Entities.User user)
        {
            _stateService.SetState(user.Id, UserStateType.SearchingProducts);

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "🔍 Введите название товара для поиска:",
                replyMarkup: new Telegram.Bot.Types.ReplyMarkups.ReplyKeyboardRemove()
            );
        }

        private async Task HandleMyShopsAsync(Message message, Core.Entities.User user)
        {
            if (user.Role < UserRole.Seller)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "❌ У вас нет прав для управления магазинами.\n\nДля создания магазина обратитесь к администратору.",
                    replyMarkup: MainKeyboards.GetMainMenuKeyboard(user.Role)
                );
                return;
            }

            var shops = await _shopService.GetUserShopsAsync(user.Id);

            if (shops.Count == 0)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "📭 У вас нет магазинов.\n\nСоздайте первый магазин:",
                    replyMarkup: ShopKeyboards.GetEmptyShopsKeyboard() // Используем новую клавиатуру
                );
                return;
            }

            var messageText = "🏪 Ваши магазины:\n\n";
            foreach (var shop in shops)
            {
                var statusEmoji = shop.Status switch
                {
                    ShopStatus.Approved => "✅",
                    ShopStatus.Pending => "⏳",
                    ShopStatus.Rejected => "❌",
                    ShopStatus.Suspended => "⚠️",
                    _ => "❓"
                };

                messageText += $"{statusEmoji} {shop.Name} ({shop.Status})\n";
            }

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: messageText,
                replyMarkup: ShopKeyboards.GetShopManagementKeyboard()
            );
        }

        private async Task HandleStatisticsAsync(Message message, Core.Entities.User user)
        {
            if (user.Role < UserRole.Seller)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "❌ У вас нет доступа к статистике."
                );
                return;
            }

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "📊 Статистика магазинов\n\nФункция статистики в разработке..."
            );
        }

        private async Task HandleAdminPanelAsync(Message message, Core.Entities.User user)
        {
            if (user.Role < UserRole.Administrator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "❌ У вас нет доступа к админ панели."
                );
                return;
            }

            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "👑 Админ панель\n\nФункция админ панели в разработке...",
                replyMarkup: MainKeyboards.GetAdminPanelKeyboard()
            );
        }

        private async Task HandleUnknownCommandAsync(Message message, Core.Entities.User user)
        {
            await _botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "🤔 Не понимаю команду. Используйте кнопки меню:",
                replyMarkup: MainKeyboards.GetMainMenuKeyboard(user.Role)
            );
        }
    }
}