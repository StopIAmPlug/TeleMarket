using Telegram.Bot.Types.ReplyMarkups;
using TeleMarket.Core.Enums;

namespace TeleMarket.Keyboards
{
    public static class ShopKeyboards
    {
        public static InlineKeyboardMarkup GetShopManagementKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("➕ Создать магазин", "create_shop"),
                    InlineKeyboardButton.WithCallbackData("📋 Мои магазины", "my_shops")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("📊 Статистика", "shop_stats"),
                    InlineKeyboardButton.WithCallbackData("🏪 Филиалы", "shop_branches")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("← Назад", "main_menu")
                }
            });
        }

        public static InlineKeyboardMarkup GetShopActionsKeyboard(int shopId)
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("📦 Товары", $"shop_products_{shopId}"),
                    InlineKeyboardButton.WithCallbackData("✏️ Редактировать", $"edit_shop_{shopId}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🏪 Филиалы", $"shop_branches_{shopId}"),
                    InlineKeyboardButton.WithCallbackData("📊 Статистика", $"shop_stats_{shopId}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("← Назад к магазинам", "my_shops")
                }
            });
        }

        public static InlineKeyboardMarkup GetShopCreationKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("❌ Отмена создания", "cancel_creation")
                }
            });
        }

        public static InlineKeyboardMarkup GetEmptyShopsKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("➕ Создать магазин", "create_shop")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("← Назад", "main_menu")
                }
            });
        }
    }
}