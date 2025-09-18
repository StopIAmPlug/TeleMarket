using Telegram.Bot.Types.ReplyMarkups;

namespace TeleMarket.Keyboards
{
    public static class ProductKeyboards
    {
        public static InlineKeyboardMarkup GetProductManagementKeyboard(int shopId)
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("➕ Добавить товар", $"add_product_{shopId}"),
                    InlineKeyboardButton.WithCallbackData("📋 Список товаров", $"list_products_{shopId}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("← Назад к магазину", $"shop_{shopId}")
                }
            });
        }

        public static InlineKeyboardMarkup GetProductActionsKeyboard(int productId)
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("📦 Фасовки", $"product_items_{productId}"),
                    InlineKeyboardButton.WithCallbackData("✏️ Редактировать", $"edit_product_{productId}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🚫 Удалить", $"delete_product_{productId}"),
                    InlineKeyboardButton.WithCallbackData("← Назад к товарам", $"list_products_{productId}")
                }
            });
        }

        public static InlineKeyboardMarkup GetProductItemKeyboard(int productId)
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("➕ Добавить фасовку", $"add_item_{productId}"),
                    InlineKeyboardButton.WithCallbackData("📋 Список фасовок", $"list_items_{productId}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("← Назад к товару", $"product_{productId}")
                }
            });
        }
    }
}