using Microsoft.EntityFrameworkCore;
using TeleMarket.Core.Entities;
using TeleMarket.Core.Enums;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public class ModerationService
    {
        private readonly ApplicationDbContext _context;

        public ModerationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Shop>> GetPendingShopsAsync()
        {
            return await _context.Shops
                .Include(s => s.Owner)
                .Where(s => s.Status == ShopStatus.Pending)
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ApproveShopAsync(int shopId)
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return false;

            shop.Status = ShopStatus.Approved;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectShopAsync(int shopId, string reason = "")
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return false;

            shop.Status = ShopStatus.Rejected;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SuspendShopAsync(int shopId, string reason = "")
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return false;

            shop.Status = ShopStatus.Suspended;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetPendingShopsCountAsync()
        {
            return await _context.Shops
                .CountAsync(s => s.Status == ShopStatus.Pending);
        }

        public async Task<List<Shop>> GetShopsNeedingModerationAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Shops
                .Include(s => s.Owner)
                .Where(s => s.Status == ShopStatus.Pending || s.Status == ShopStatus.Suspended)
                .OrderBy(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}