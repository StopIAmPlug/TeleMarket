using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TeleMarket.Core.Enums;

namespace TeleMarket.Core.Entities
{
    public class User
    {
        [Key]
        public long Id { get; set; } // Telegram UserId
        public string? Username { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public decimal Reputation { get; set; } = 5.0m;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastActivity { get; set; } = DateTime.UtcNow;

        public virtual List<Shop> Shops { get; set; } = new();
        public virtual List<Order> Orders { get; set; } = new();
        public virtual List<Review> Reviews { get; set; } = new();
    }
}