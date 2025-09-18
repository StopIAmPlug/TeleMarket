using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using TeleMarket.Core.Enums;
using TeleMarket.Keyboards;
using TeleMarket.Services;

namespace TeleMarket.Handlers.CallbackHandlers
{
    public class CallbackHandler
    {
        private readonly ITelegramBotClient _botClient;
        private readonly UserService _userService;
        private readonly ShopService _shopService;
        private readonly AdminService _adminService;
        private readonly StateService _stateService;

        public CallbackHandler(ITelegramBotClient botClient, UserService userService,
                             ShopService shopService, AdminService adminService,
                             StateService stateService)
        {
            _botClient = botClient;
            _userService = userService;
            _shopService = shopService;
            _adminService = adminService;
            _stateService = stateService;
        }

        public async Task HandleCallbackAsync(CallbackQuery callbackQuery)
        {
            if (callbackQuery.Data == null) return;

            await _userService.GetOrCreateUserAsync(
                callbackQuery.From.Id,
                callbackQuery.From.Username,
                callbackQuery.From.FirstName
            );

            var user = await _userService.GetUserByIdAsync(callbackQuery.From.Id);
            if (user == null) return;

            try
            {
                switch (callbackQuery.Data)
                {
                    case "main_menu":
                        await HandleMainMenuAsync(callbackQuery, user);
                        break;
                    case "create_shop":
                        await HandleCreateShopAsync(callbackQuery, user);
                        break;
                    case "my_shops":
                        await HandleMyShopsAsync(callbackQuery, user);
                        break;
                    case "cancel_creation":
                        await HandleCancelCreationAsync(callbackQuery, user);
                        break;
                    case "admin_panel":
                        await HandleAdminPanelAsync(callbackQuery, user);
                        break;
                    case "admin_broadcast":
                        await HandleAdminBroadcastAsync(callbackQuery, user);
                        break;
                    case "broadcast_text":
                        await HandleBroadcastTextAsync(callbackQuery, user);
                        break;
                    case "moderation_main":
                        await HandleModerationMainAsync(callbackQuery, user);
                        break;
                    case "moderation_pending":
                        await HandleModerationPendingAsync(callbackQuery, user);
                        break;
                    default:
                        if (callbackQuery.Data.StartsWith("moderation_approve_"))
                        {
                            var shopId = int.Parse(callbackQuery.Data.Split('_')[2]);
                            await HandleModerationApproveAsync(callbackQuery, user, shopId);
                        }
                        else
                        {
                            await HandleDefaultCallbackAsync(callbackQuery, user);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Произошла ошибка при обработке запроса"
                );
            }

            await _botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
        }

        private async Task HandleModerationStatsAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var pendingCount = (await _shopService.GetShopsByStatusAsync(ShopStatus.Pending)).Count;
            var approvedCount = (await _shopService.GetShopsByStatusAsync(ShopStatus.Approved)).Count;
            var rejectedCount = (await _shopService.GetShopsByStatusAsync(ShopStatus.Rejected)).Count;
            var suspendedCount = (await _shopService.GetShopsByStatusAsync(ShopStatus.Suspended)).Count;

            var statsText = $"📊 Статистика модерации:\n\n" +
                           $"✅ Одобрено: {approvedCount}\n" +
                           $"⏳ На проверке: {pendingCount}\n" +
                           $"❌ Отклонено: {rejectedCount}\n" +
                           $"⚠️ Заблокировано: {suspendedCount}";

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: statsText,
                replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
            );
        }

        private async Task HandleModerationSuspendedAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var suspendedShops = await _shopService.GetShopsByStatusAsync(ShopStatus.Suspended);

            if (suspendedShops.Count == 0)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "✅ Нет заблокированных магазинов!",
                    replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
                );
                return;
            }

            var messageText = "⚠️ Заблокированные магазины:\n\n";
            foreach (var shop in suspendedShops.Take(10))
            {
                messageText += $"🏪 {shop.Name} (ID: {shop.Id})\n";
                messageText += $"👤 Владелец: {shop.Owner?.FirstName}\n";
                messageText += $"📅 Заблокирован: {shop.CreatedAt:dd.MM.yyyy}\n\n";
            }

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: messageText,
                replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
            );
        }

        private async Task HandleModerationRejectAsync(CallbackQuery callbackQuery, Core.Entities.User user, int shopId)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var success = await _shopService.UpdateShopStatusAsync(shopId, ShopStatus.Rejected);

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: success ?
                    $"❌ Магазин #{shopId} отклонен!" :
                    $"❌ Ошибка при отклонении магазина #{shopId}",
                replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
            );
        }

        private async Task HandleModerationSuspendAsync(CallbackQuery callbackQuery, Core.Entities.User user, int shopId)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var success = await _shopService.UpdateShopStatusAsync(shopId, ShopStatus.Suspended);

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: success ?
                    $"⚠️ Магазин #{shopId} заблокирован!" :
                    $"❌ Ошибка при блокировке магазина #{shopId}",
                replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
            );
        }

        private async Task HandleShopDetailsAsync(CallbackQuery callbackQuery, Core.Entities.User user, int shopId)
        {
            var shop = await _shopService.GetShopByIdAsync(shopId);
            if (shop == null)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Магазин не найден"
                );
                return;
            }

            var shopText = $"🏪 Магазин: {shop.Name}\n\n" +
                          $"📝 Описание: {shop.Description}\n" +
                          $"📞 Контакты: {shop.Contacts}\n" +
                          $"🎭 Статус: {shop.Status}\n" +
                          $"⭐ Рейтинг: {shop.Rating}/5\n" +
                          $"💰 Баланс: {shop.Balance} руб.\n" +
                          $"👤 Владелец: {shop.Owner?.FirstName}";

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: shopText,
                replyMarkup: ShopKeyboards.GetShopActionsKeyboard(shopId)
            );
        }

        private async Task HandleCancelCreationAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            _stateService.ClearState(user.Id);

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: "❌ Создание магазина отменено",
                replyMarkup: MainKeyboards.GetMainMenuKeyboard(user.Role)
            );
        }

        private async Task HandleMainMenuAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: "🏠 Главное меню",
                replyMarkup: MainKeyboards.GetMainMenuKeyboard(user.Role)
            );
        }

        private async Task HandleCreateShopAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (!await _userService.CanCreateShopAsync(user.Id))
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Вы не можете создать магазин. Обратитесь к администратору."
                );
                return;
            }

            _stateService.SetState(user.Id, UserStateType.CreatingShop, new Dictionary<string, object> { ["step"] = 1 });

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: "🏪 Создание магазина\n\nВведите название магазина:",
                replyMarkup: ShopKeyboards.GetShopCreationKeyboard()
            );
        }

        private async Task HandleMyShopsAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            var shops = await _shopService.GetUserShopsAsync(user.Id);

            if (shops.Count == 0)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "📭 У вас нет магазинов.",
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
                chatId: callbackQuery.From.Id,
                text: messageText,
                replyMarkup: ShopKeyboards.GetShopManagementKeyboard()
            );
        }

        private async Task HandleAdminPanelAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Administrator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var stats = await _adminService.GetSystemStatsAsync();
            var statsText = $"👑 Админ панель\n\n" +
                           $"👥 Пользователей: {stats.TotalUsers}\n" +
                           $"🏪 Магазинов: {stats.TotalShops}\n" +
                           $"📦 Товаров: {stats.TotalProducts}\n" +
                           $"🛒 Заказов: {stats.TotalOrders}\n" +
                           $"⏳ На модерации: {stats.PendingShops}";

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: statsText,
                replyMarkup: MainKeyboards.GetAdminPanelKeyboard()
            );
        }
        private async Task HandleModerationMainAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: "⚡ Панель модерации\n\nВыберите раздел:",
                replyMarkup: ModerationKeyboards.GetModerationMainKeyboard()
            );
        }

        private async Task HandleModerationPendingAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var pendingShops = await _shopService.GetShopsByStatusAsync(ShopStatus.Pending);

            if (pendingShops.Count == 0)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "✅ Нет магазинов на модерации!",
                    replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
                );
                return;
            }

            var messageText = "⏳ Магазины на модерации:\n\n";
            foreach (var shop in pendingShops.Take(10))
            {
                messageText += $"🏪 {shop.Name}\n";
                messageText += $"👤 Владелец: {shop.Owner?.FirstName}\n";
                messageText += $"📅 Создан: {shop.CreatedAt:dd.MM.yyyy}\n";
                messageText += $"🔹 ID: {shop.Id}\n\n";
            }

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: messageText,
                replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
            );
        }

        private async Task HandleModerationApproveAsync(CallbackQuery callbackQuery, Core.Entities.User user, int shopId)
        {
            if (user.Role < UserRole.Moderator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            var success = await _shopService.UpdateShopStatusAsync(shopId, ShopStatus.Approved);

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: success ?
                    $"✅ Магазин #{shopId} одобрен!" :
                    $"❌ Ошибка при одобрении магазина #{shopId}",
                replyMarkup: ModerationKeyboards.GetModerationActionsKeyboard()
            );
        }

        private async Task HandleAdminBroadcastAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Administrator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: "📢 Выберите тип рассылки:",
                replyMarkup: MainKeyboards.GetAdminBroadcastKeyboard()
            );
        }

        private async Task HandleBroadcastTextAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            if (user.Role < UserRole.Administrator)
            {
                await _botClient.SendTextMessageAsync(
                    chatId: callbackQuery.From.Id,
                    text: "❌ Доступ запрещен"
                );
                return;
            }

            _stateService.SetState(user.Id, UserStateType.None, new Dictionary<string, object>
            {
                ["broadcast_type"] = "text",
                ["step"] = 1
            });

            await _botClient.SendTextMessageAsync(
               chatId: callbackQuery.From.Id,
              text: "📝 Введите текст для рассылки:",
             replyMarkup: new InlineKeyboardMarkup(new[]
            {
               new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "admin_panel") }
                })
            );
        }

        private async Task HandleDefaultCallbackAsync(CallbackQuery callbackQuery, Core.Entities.User user)
        {
            await _botClient.SendTextMessageAsync(
                chatId: callbackQuery.From.Id,
                text: "🤔 Неизвестная команда",
                replyMarkup: MainKeyboards.GetMainMenuKeyboard(user.Role)
            );
        }
    }
}