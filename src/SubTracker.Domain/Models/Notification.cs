using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SubTracker.Domain.Enums;

namespace SubTracker.Domain.Models;

public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int? SubscriptionId { get; set; }

    [ForeignKey(nameof(SubscriptionId))]
    public Subscription? Subscription { get; set; }

    [Required, MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public NotificationType Type { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
