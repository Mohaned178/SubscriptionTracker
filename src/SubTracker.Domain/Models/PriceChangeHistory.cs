using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SubTracker.Domain.Models;

public class PriceChangeHistory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int SubscriptionId { get; set; }

    [ForeignKey(nameof(SubscriptionId))]
    public Subscription Subscription { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal OldAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal NewAmount { get; set; }

    [MaxLength(5)]
    public string OldCurrency { get; set; } = string.Empty;

    [MaxLength(5)]
    public string NewCurrency { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
