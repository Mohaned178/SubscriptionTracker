using System.ComponentModel.DataAnnotations.Schema;

namespace SubTracker.Domain.Models;

public class SubscriptionTag
{
    public int SubscriptionId { get; set; }

    [ForeignKey(nameof(SubscriptionId))]
    public Subscription Subscription { get; set; } = null!;

    public int TagId { get; set; }

    [ForeignKey(nameof(TagId))]
    public Tag Tag { get; set; } = null!;
}
