using Microsoft.EntityFrameworkCore;
using TeleMarket.Core.Entities;
using TeleMarket.Core.Enums;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetOrCreateUserAsync(long userId, string? username, string firstName)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                user = new User
                {
                    Id = userId,
                    Username = username,
                    FirstName = firstName,
                    Role = UserRole.User,
                    Reputation = 5.0m,
                    CreatedAt = DateTime.UtcNow,
                    LastActivity = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                user.LastActivity = DateTime.UtcNow;
                user.Username = username; // Обновляем username если изменился
                user.FirstName = firstName; // Обновляем имя если изменилось
                await _context.SaveChangesAsync();
            }

            return user;
        }

        public async Task<bool> CanCreateShopAsync(long userId)
        {
            var user = await _context.Users
                .Include(u => u.Shops)
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user != null && user.Role >= UserRole.Seller &&
                   user.Shops.Count(s => s.Status != ShopStatus.Rejected) < 5;
        }

        public async Task UpdateUserRoleAsync(long userId, UserRole newRole)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Role = newRole;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateUserActivityAsync(long userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.LastActivity = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<User?> GetUserByIdAsync(long userId)
        {
            return await _context.Users
                .Include(u => u.Shops)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<List<User>> GetUsersByRoleAsync(UserRole role)
        {
            return await _context.Users
                .Where(u => u.Role == role)
                .ToListAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateUserReputationAsync(long userId, decimal reputationChange)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.Reputation = Math.Max(0, Math.Min(5, user.Reputation + reputationChange));
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUserShopCountAsync(long userId)
        {
            return await _context.Shops
                .Where(s => s.OwnerUserId == userId && s.Status != ShopStatus.Rejected)
                .CountAsync();
        }

        public async Task<int> GetUserOrderCountAsync(long userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .CountAsync();
        }

        public async Task<bool> IsUserModeratorAsync(long userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user != null && user.Role >= UserRole.Moderator;
        }

        public async Task<bool> IsUserAdministratorAsync(long userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user != null && user.Role >= UserRole.Administrator;
        }

        public async Task<bool> DeleteUserAsync(long userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<User>> GetInactiveUsersAsync(TimeSpan inactivityThreshold)
        {
            var thresholdDate = DateTime.UtcNow - inactivityThreshold;
            return await _context.Users
                .Where(u => u.LastActivity < thresholdDate)
                .ToListAsync();
        }

        public async Task<int> GetTotalUsersCountAsync()
        {
            return await _context.Users.CountAsync();
        }

        public async Task<int> GetUsersCountByRoleAsync(UserRole role)
        {
            return await _context.Users
                .Where(u => u.Role == role)
                .CountAsync();
        }
    }
}