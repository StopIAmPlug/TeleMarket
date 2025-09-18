using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TeleMarket.Core.Enums;

namespace TeleMarket.Core.Entities
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public long UserId { get; set; }

        [Required]
        public int ProductItemId { get; set; }

        public int? ShopBranchId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.AwaitingPayment;

        public string? ShippingAddress { get; set; }
        public string? CustomerNotes { get; set; }
        public string? AdminNotes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? DisputedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("ProductItemId")]
        public virtual ProductItem ProductItem { get; set; } = null!;

        [ForeignKey("ShopBranchId")]
        public virtual ShopBranch? ShopBranch { get; set; }

        public virtual Review? Review { get; set; }
    }
}