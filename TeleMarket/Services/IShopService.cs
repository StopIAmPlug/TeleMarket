using Microsoft.EntityFrameworkCore;
using TeleMarket.Core.Entities;
using TeleMarket.Core.Enums;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public interface IShopService
    {
        Task<Shop?> CreateShopAsync(long ownerId, string name, string description, string contacts);
        Task<List<Shop>> GetUserShopsAsync(long userId);
        Task<bool> UpdateShopStatusAsync(int shopId, ShopStatus status);
    }

    public class ShopService : IShopService
    {
        private readonly ApplicationDbContext _context;

        public ShopService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Shop?> CreateShopAsync(long ownerId, string name, string description, string contacts)
        {
            var user = await _context.Users.FindAsync(ownerId);
            if (user == null) return null;

            var shop = new Shop
            {
                OwnerUserId = ownerId,
                Name = name,
                Description = description,
                Contacts = contacts,
                Status = ShopStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Shops.Add(shop);
            await _context.SaveChangesAsync();
            return shop;
        }

        public async Task<List<Shop>> GetUserShopsAsync(long userId)
        {
            return await _context.Shops
                .Where(s => s.OwnerUserId == userId)
                .ToListAsync();
        }

        public async Task<bool> UpdateShopStatusAsync(int shopId, ShopStatus status)
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return false;

            shop.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Shop?> GetShopByIdAsync(int shopId)
        {
            return await _context.Shops
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.Id == shopId);
        }
        public async Task<List<Shop>> GetShopsByStatusAsync(ShopStatus status)
        {
            return await _context.Shops
                .Where(s => s.Status == status)
                .ToListAsync();
        }
        public async Task<List<Shop>> GetApprovedShopsAsync()
        {
            return await _context.Shops
                .Include(s => s.Owner)
                .Where(s => s.Status == ShopStatus.Approved)
                .ToListAsync();
        }

        public async Task<bool> UpdateShopAsync(int shopId, string name, string description, string contacts)
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return false;

            shop.Name = name;
            shop.Description = description;
            shop.Contacts = contacts;
            _context.Shops.Update(shop);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateShopBalanceAsync(int shopId, decimal amount)
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return false;

            shop.Balance += amount;
            _context.Shops.Update(shop);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}