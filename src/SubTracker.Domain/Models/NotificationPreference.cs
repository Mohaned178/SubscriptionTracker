using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SubTracker.Domain.Models;

public class NotificationPreference
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public bool EmailEnabled { get; set; } = true;
    public bool InAppEnabled { get; set; } = true;


    public int SubscriptionReminderDays { get; set; } = 3;


    public int TaskReminderMinutes { get; set; } = 60;

    public bool DailySummaryEnabled { get; set; }
    public TimeOnly? DailySummaryTime { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
