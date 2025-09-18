using Microsoft.EntityFrameworkCore;
using TeleMarket.Core.Entities;
using TeleMarket.Core.Enums;
using TeleMarket.Data;

namespace TeleMarket.Services
{
    public interface IOrderService
    {
        Task<Order?> CreateOrderAsync(long userId, int productItemId, int quantity, int? shopBranchId = null);
        Task<List<Order>> GetUserOrdersAsync(long userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<Order?> GetOrderByIdAsync(int orderId);
    }

    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> CreateOrderAsync(long userId, int productItemId, int quantity, int? shopBranchId = null)
        {
            var user = await _context.Users.FindAsync(userId);
            var productItem = await _context.ProductItems
                .Include(pi => pi.Product)
                .FirstOrDefaultAsync(pi => pi.Id == productItemId);

            if (user == null || productItem == null || quantity <= 0)
                return null;

            if (quantity > productItem.Quantity)
                return null;

            var order = new Order
            {
                UserId = userId,
                ProductItemId = productItemId,
                ShopBranchId = shopBranchId,
                Quantity = quantity,
                TotalPrice = productItem.Price * quantity,
                Status = OrderStatus.AwaitingPayment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<List<Order>> GetUserOrdersAsync(long userId)
        {
            return await _context.Orders
                .Include(o => o.ProductItem)
                .ThenInclude(pi => pi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = status;

            // Обновляем временные метки в зависимости от статуса
            switch (status)
            {
                case OrderStatus.Paid:
                    order.PaidAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Shipping:
                    order.ShippedAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Completed:
                    order.CompletedAt = DateTime.UtcNow;
                    break;
                case OrderStatus.Disputed:
                    order.DisputedAt = DateTime.UtcNow;
                    break;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.ProductItem)
                .ThenInclude(pi => pi.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
    }
}