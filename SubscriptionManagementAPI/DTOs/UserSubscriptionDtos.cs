using System.ComponentModel.DataAnnotations;
using SubscriptionManagementAPI.Enums;

namespace SubscriptionManagementAPI.DTOs
{
    public class CreateUserSubscriptionDto
    {
        [Required]
        public int SubscriptionPlanId { get; set; }

        [Required]
        [StringLength(100)]
        public string PaymentMethod { get; set; } = string.Empty;

        public Dictionary<string, object>? PaymentDetails { get; set; }
    }

    public class UserSubscriptionDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SubscriptionPlanId { get; set; }
        public string SubscriptionPlanName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string CancellationReason { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new List<string>();
    }

    public class CancelSubscriptionDto
    {
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}
