using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SubTracker.Domain.Enums;

namespace SubTracker.Domain.Models;

public class Subscription
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public Category Category { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(5)]
    public string Currency { get; set; } = "GBP";

    [Required]
    public BillingCycle BillingCycle { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime NextBillingDate { get; set; }
    public DateTime? LastPaidDate { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    [MaxLength(500)]
    public string? Notes { get; set; }

    [MaxLength(300)]
    public string? CompanyInfo { get; set; }

    public bool IsTrial { get; set; } = false;
    public DateTime? TrialEndDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PausedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    [MaxLength(500)]
    public string? CancellationReason { get; set; }


    public ICollection<SubscriptionHistory> History { get; set; } = new List<SubscriptionHistory>();
    public ICollection<SubscriptionTag> SubscriptionTags { get; set; } = new List<SubscriptionTag>();
}
