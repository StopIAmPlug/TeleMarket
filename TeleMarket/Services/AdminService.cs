using Microsoft.EntityFrameworkCore;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using TeleMarket.Core.Entities;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public class AdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITelegramBotClient _botClient;

        public AdminService(ApplicationDbContext context, ITelegramBotClient botClient)
        {
            _context = context;
            _botClient = botClient;
        }

        public async Task<bool> SendBroadcastToAllUsersAsync(string messageText)
        {
            try
            {
                var users = await _context.Users.ToListAsync();
                foreach (var user in users)
                {
                    try
                    {
                        await _botClient.SendTextMessageAsync(
                            chatId: user.Id,
                            text: $"📢 Рассылка от администратора:\n\n{messageText}"
                        );
                        await Task.Delay(100); // Чтобы не спамить Telegram API
                    }
                    catch (Exception ex)
                    {
                        // Логируем ошибки отправки конкретному пользователю
                        Console.WriteLine($"Ошибка отправки пользователю {user.Id}: {ex.Message}");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка рассылки: {ex.Message}");
                return false;
            }
        }

       /* public async Task<bool> SendBroadcastWithPhotoAsync(string photoFileId, string caption)
        {
            try
            {
                var users = await _context.Users.ToListAsync();
                foreach (var user in users)
                {
                    try
                    {
                        await _botClient.SendPhotoAsync(
                            chatId: user.Id,
                            photo: photoFileId,
                            caption: $"📢 Рассылка от администратора:\n\n{caption}"
                        );
                        await Task.Delay(100);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка отправки фото пользователю {user.Id}: {ex.Message}");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка фото-рассылки: {ex.Message}");
                return false;
            }
        }*/

        public async Task<bool> SendBroadcastWithButtonsAsync(string messageText, InlineKeyboardMarkup keyboard)
        {
            try
            {
                var users = await _context.Users.ToListAsync();
                foreach (var user in users)
                {
                    try
                    {
                        await _botClient.SendTextMessageAsync(
                            chatId: user.Id,
                            text: $"📢 Рассылка от администратора:\n\n{messageText}",
                            replyMarkup: keyboard
                        );
                        await Task.Delay(100);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка отправки с кнопками пользователю {user.Id}: {ex.Message}");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка рассылки с кнопками: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Core.Entities.User>> GetAllUsersAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalUsersCountAsync()
        {
            return await _context.Users.CountAsync();
        }

        public async Task<bool> UpdateUserRoleAsync(long userId, Core.Enums.UserRole newRole)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.Role = newRole;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<SystemStats> GetSystemStatsAsync()
        {
            return new SystemStats
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalShops = await _context.Shops.CountAsync(),
                TotalProducts = await _context.Products.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                PendingShops = await _context.Shops.CountAsync(s => s.Status == Core.Enums.ShopStatus.Pending)
            };
        }

        public class SystemStats
        {
            public int TotalUsers { get; set; }
            public int TotalShops { get; set; }
            public int TotalProducts { get; set; }
            public int TotalOrders { get; set; }
            public int PendingShops { get; set; }
        }
    }
}