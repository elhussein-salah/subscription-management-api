using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SubscriptionManagementAPI.Enums;

namespace SubscriptionManagementAPI.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public int? UserSubscriptionId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string Currency { get; set; } = "USD";

        [Required]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [StringLength(255)]
        public string TransactionId { get; set; } = string.Empty;

        [StringLength(100)]
        public string PaymentMethod { get; set; } = string.Empty;

        [StringLength(500)]
        public string PaymentDetails { get; set; } = string.Empty; // JSON for additional payment info

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedAt { get; set; }

        [StringLength(500)]
        public string FailureReason { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("UserSubscriptionId")]
        public virtual UserSubscription? UserSubscription { get; set; }
    }
}
