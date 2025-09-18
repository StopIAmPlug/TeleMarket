using Telegram.Bot.Types.ReplyMarkups;
using TeleMarket.Core.Enums;

namespace TeleMarket.Keyboards
{
    public static class MainKeyboards
    {
        public static ReplyKeyboardMarkup GetMainMenuKeyboard(UserRole role)
        {
            var buttons = new List<KeyboardButton[]>
            {
                new[] { new KeyboardButton("🛒 Каталог магазинов"), new KeyboardButton("🔍 Поиск товаров") },
                new[] { new KeyboardButton("👤 Профиль"), new KeyboardButton("❓ Помощь") },
                new[] { new KeyboardButton("📞 Контакты") }
            };

            if (role >= UserRole.Seller)
            {
                buttons.Insert(1, new[] { new KeyboardButton("🏪 Мои магазины") });
                buttons.Insert(2, new[] { new KeyboardButton("📊 Статистика") });
            }

            if (role >= UserRole.Moderator)
            {
                buttons.Insert(buttons.Count - 1, new[] { new KeyboardButton("⚡ Модерация") });
            }

            if (role >= UserRole.Administrator)
            {
                buttons.Insert(buttons.Count - 1, new[] { new KeyboardButton("👑 Админ панель") });
            }

            return new ReplyKeyboardMarkup(buttons) { ResizeKeyboard = true };
        }

        public static InlineKeyboardMarkup GetBackToMainMenuKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("← Назад в меню", "main_menu") }
            });
        }

        public static InlineKeyboardMarkup GetProfileKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("✏️ Изменить данные", "edit_profile") },
                new[] { InlineKeyboardButton.WithCallbackData("📊 Моя статистика", "my_stats") },
                new[] { InlineKeyboardButton.WithCallbackData("← Назад", "main_menu") }
            });
        }

        public static InlineKeyboardMarkup GetHelpKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("📚 FAQ", "faq") },
                new[] { InlineKeyboardButton.WithCallbackData("📋 Правила", "rules") },
                new[] { InlineKeyboardButton.WithCallbackData("🆘 Техподдержка", "support") },
                new[] { InlineKeyboardButton.WithCallbackData("← Назад", "main_menu") }
            });
        }

        public static InlineKeyboardMarkup GetContactsKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithUrl("📞 Телеграм поддержка", "https://t.me/your_support") },
                new[] { InlineKeyboardButton.WithUrl("📧 Email", "mailto:support@telemarket.com") },
                new[] { InlineKeyboardButton.WithCallbackData("← Назад", "main_menu") }
            });
        }

        public static InlineKeyboardMarkup GetAdminPanelKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("📢 Создать рассылку", "admin_broadcast") },
                new[] { InlineKeyboardButton.WithCallbackData("🛠 Управление пользователями", "admin_users") },
                new[] { InlineKeyboardButton.WithCallbackData("⚙️ Настройки системы", "admin_settings") },
                new[] { InlineKeyboardButton.WithCallbackData("📊 Статистика системы", "admin_stats") },
                new[] { InlineKeyboardButton.WithCallbackData("← Назад", "main_menu") }
            });
        }

        public static InlineKeyboardMarkup GetAdminBroadcastKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("📝 Текстовая рассылка", "broadcast_text") },
                new[] { InlineKeyboardButton.WithCallbackData("🖼 Рассылка с фото", "broadcast_photo") },
                new[] { InlineKeyboardButton.WithCallbackData("📋 Рассылка с кнопками", "broadcast_buttons") },
                new[] { InlineKeyboardButton.WithCallbackData("← Назад", "admin_panel") }
            });
        }
    }
}