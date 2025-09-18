using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TeleMarket.Core.Enums;

namespace TeleMarket.Core.Entities
{
    public class Shop
    {
        [Key]
        public int Id { get; set; }
        public long OwnerUserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Contacts { get; set; } = string.Empty;
        public string? LogoFileId { get; set; }
        public ShopStatus Status { get; set; } = ShopStatus.Pending;
        public decimal Rating { get; set; } = 0;
        public decimal Balance { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("OwnerUserId")]
        public virtual User Owner { get; set; } = null!;
        public virtual List<Product> Products { get; set; } = new();
        public virtual List<ShopBranch> Branches { get; set; } = new();
        public virtual List<Order> Orders { get; set; } = new();
    }
}