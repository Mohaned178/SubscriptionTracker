namespace SubTracker.Application.DTOs.Notifications;

public class NotificationResponseDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string Type { get; set; } = string.Empty;
    public int? SubscriptionId { get; set; }
    public string? SubscriptionName { get; set; }
    public DateTime CreatedAt { get; set; }
}
