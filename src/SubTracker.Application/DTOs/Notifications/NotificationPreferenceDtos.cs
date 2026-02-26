namespace SubTracker.Application.DTOs.Notifications;

public class NotificationPreferenceDto
{
    public bool EmailEnabled { get; set; }
    public bool InAppEnabled { get; set; }
    public int SubscriptionReminderDays { get; set; }
    public int TaskReminderMinutes { get; set; }
    public bool DailySummaryEnabled { get; set; }
    public TimeOnly? DailySummaryTime { get; set; }
}

public class UpdateNotificationPreferenceDto
{
    public bool? EmailEnabled { get; set; }
    public bool? InAppEnabled { get; set; }
    public int? SubscriptionReminderDays { get; set; }
    public int? TaskReminderMinutes { get; set; }
    public bool? DailySummaryEnabled { get; set; }
    public TimeOnly? DailySummaryTime { get; set; }
}
