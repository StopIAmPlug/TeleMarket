using Microsoft.EntityFrameworkCore;
using TeleMarket.Core.Entities;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public interface IBranchService
    {
        Task<ShopBranch?> CreateBranchAsync(int shopId, string name, string address);
        Task<List<ShopBranch>> GetShopBranchesAsync(int shopId);
        Task<bool> UpdateBranchStatusAsync(int branchId, bool isActive);
    }

    public class BranchService : IBranchService
    {
        private readonly ApplicationDbContext _context;

        public BranchService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ShopBranch?> CreateBranchAsync(int shopId, string name, string address)
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return null;

            var branch = new ShopBranch
            {
                ShopId = shopId,
                Name = name,
                Address = address,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ShopBranches.Add(branch);
            await _context.SaveChangesAsync();
            return branch;
        }

        public async Task<List<ShopBranch>> GetShopBranchesAsync(int shopId)
        {
            return await _context.ShopBranches
                .Where(b => b.ShopId == shopId && b.IsActive)
                .ToListAsync();
        }

        public async Task<bool> UpdateBranchStatusAsync(int branchId, bool isActive)
        {
            var branch = await _context.ShopBranches.FindAsync(branchId);
            if (branch == null) return false;

            branch.IsActive = isActive;
            branch.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}