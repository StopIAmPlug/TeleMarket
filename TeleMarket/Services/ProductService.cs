using Microsoft.EntityFrameworkCore;
using TeleMarket.Core.Entities;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> CreateProductAsync(int shopId, string name, string description, int categoryId, string? photoFileId = null)
        {
            var shop = await _context.Shops.FindAsync(shopId);
            if (shop == null) return null;

            var category = await _context.Categories.FindAsync(categoryId);
            if (category == null) return null;

            var product = new Product
            {
                ShopId = shopId,
                Name = name,
                Description = description,
                CategoryId = categoryId,
                PhotoFileId = photoFileId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<List<Product>> GetShopProductsAsync(int shopId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Items)
                .Where(p => p.ShopId == shopId && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Items)
                .Include(p => p.Shop)
                .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);
        }

        public async Task<bool> UpdateProductAsync(int productId, string name, string description, int categoryId, string? photoFileId = null)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            product.Name = name;
            product.Description = description;
            product.CategoryId = categoryId;
            if (photoFileId != null)
                product.PhotoFileId = photoFileId;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ProductItem?> AddProductItemAsync(int productId, string name, decimal price, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return null;

            var productItem = new ProductItem
            {
                ProductId = productId,
                Name = name,
                Price = price,
                Quantity = quantity,
                IsAvailable = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ProductItems.Add(productItem);
            await _context.SaveChangesAsync();
            return productItem;
        }

        public async Task<bool> UpdateProductItemAsync(int itemId, string name, decimal price, int quantity, bool isAvailable)
        {
            var item = await _context.ProductItems.FindAsync(itemId);
            if (item == null) return false;

            item.Name = name;
            item.Price = price;
            item.Quantity = quantity;
            item.IsAvailable = isAvailable;
            item.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Product>> SearchProductsAsync(string searchTerm, int? categoryId = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Items)
                .Include(p => p.Shop)
                .Where(p => p.IsActive && p.Shop.Status == Core.Enums.ShopStatus.Approved);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> CreateCategoryAsync(string name, string description)
        {
            var category = new Category
            {
                Name = name,
                Description = description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
    }
}