using Telegram.Bot.Types.ReplyMarkups;

namespace TeleMarket.Keyboards
{
    public static class ModerationKeyboards
    {
        public static InlineKeyboardMarkup GetModerationMainKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("⏳ Магазины на модерации", "moderation_pending"),
                    InlineKeyboardButton.WithCallbackData("⚠️ Заблокированные", "moderation_suspended")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("📊 Статистика модерации", "moderation_stats"),
                    InlineKeyboardButton.WithCallbackData("← Назад", "main_menu")
                }
            });
        }

        public static InlineKeyboardMarkup GetShopModerationKeyboard(int shopId)
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("✅ Одобрить", $"moderation_approve_{shopId}"),
                    InlineKeyboardButton.WithCallbackData("❌ Отклонить", $"moderation_reject_{shopId}")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("⚠️ Заблокировать", $"moderation_suspend_{shopId}"),
                    InlineKeyboardButton.WithCallbackData("← Назад", "moderation_pending")
                }
            });
        }

        public static InlineKeyboardMarkup GetModerationActionsKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🔄 Обновить список", "moderation_pending"),
                    InlineKeyboardButton.WithCallbackData("📋 Вся статистика", "moderation_stats")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("← Назад", "moderation_main")
                }
            });
        }
    }
}