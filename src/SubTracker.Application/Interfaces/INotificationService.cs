using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Notifications;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces;

public interface INotificationService
{
    Task<PaginatedResponse<NotificationResponseDto>> GetUserNotificationsAsync(string userId, int page, int pageSize);
    Task<int> GetUnreadCountAsync(string userId);
    Task CreateNotificationAsync(string userId, int? subscriptionId, string message, NotificationType type);
    Task<bool> MarkAsReadAsync(int id, string userId);
    Task<bool> MarkAllAsReadAsync(string userId);
    Task<bool> DeleteAsync(int id, string userId);
    Task<NotificationPreferenceDto> GetPreferencesAsync(string userId);
    Task<NotificationPreferenceDto> UpdatePreferencesAsync(string userId, UpdateNotificationPreferenceDto dto);
}
