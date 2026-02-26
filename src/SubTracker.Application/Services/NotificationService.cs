using AutoMapper;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Notifications;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public NotificationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedResponse<NotificationResponseDto>> GetUserNotificationsAsync(string userId, int page, int pageSize)
    {
        var (notifications, totalCount) = await _unitOfWork.Notifications.GetUserNotificationsPaginatedAsync(userId, page, pageSize);

        return new PaginatedResponse<NotificationResponseDto>
        {
            Items = _mapper.Map<List<NotificationResponseDto>>(notifications),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _unitOfWork.Notifications.GetUnreadCountAsync(userId);
    }

    public async Task CreateNotificationAsync(string userId, int? subscriptionId, string message, NotificationType type)
    {
        var notification = new Notification
        {
            UserId = userId,
            SubscriptionId = subscriptionId,
            Message = message,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> MarkAsReadAsync(int id, string userId)
    {
        var notification = await _unitOfWork.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        if (notification == null) return false;

        notification.IsRead = true;
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarkAllAsReadAsync(string userId)
    {
        var unreadNotifications = await _unitOfWork.Notifications.GetUnreadByUserAsync(userId);

        foreach (var notification in unreadNotifications)
        {
            notification.IsRead = true;
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var notification = await _unitOfWork.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        if (notification == null) return false;

        _unitOfWork.Notifications.Remove(notification);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<NotificationPreferenceDto> GetPreferencesAsync(string userId)
    {
        var pref = await _unitOfWork.NotificationPreferences.GetByUserIdAsync(userId);

        if (pref == null)
        {
            pref = new NotificationPreference { UserId = userId, CreatedAt = DateTime.UtcNow };
            await _unitOfWork.NotificationPreferences.AddAsync(pref);
            await _unitOfWork.SaveChangesAsync();
        }

        return new NotificationPreferenceDto
        {
            EmailEnabled = pref.EmailEnabled,
            InAppEnabled = pref.InAppEnabled,
            SubscriptionReminderDays = pref.SubscriptionReminderDays,
            TaskReminderMinutes = pref.TaskReminderMinutes,
            DailySummaryEnabled = pref.DailySummaryEnabled,
            DailySummaryTime = pref.DailySummaryTime
        };
    }

    public async Task<NotificationPreferenceDto> UpdatePreferencesAsync(string userId, UpdateNotificationPreferenceDto dto)
    {
        var pref = await _unitOfWork.NotificationPreferences.GetByUserIdAsync(userId);

        if (pref == null)
        {
            pref = new NotificationPreference { UserId = userId, CreatedAt = DateTime.UtcNow };
            await _unitOfWork.NotificationPreferences.AddAsync(pref);
        }

        if (dto.EmailEnabled.HasValue) pref.EmailEnabled = dto.EmailEnabled.Value;
        if (dto.InAppEnabled.HasValue) pref.InAppEnabled = dto.InAppEnabled.Value;
        if (dto.SubscriptionReminderDays.HasValue) pref.SubscriptionReminderDays = dto.SubscriptionReminderDays.Value;
        if (dto.TaskReminderMinutes.HasValue) pref.TaskReminderMinutes = dto.TaskReminderMinutes.Value;
        if (dto.DailySummaryEnabled.HasValue) pref.DailySummaryEnabled = dto.DailySummaryEnabled.Value;
        if (dto.DailySummaryTime.HasValue) pref.DailySummaryTime = dto.DailySummaryTime.Value;

        pref.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        return new NotificationPreferenceDto
        {
            EmailEnabled = pref.EmailEnabled,
            InAppEnabled = pref.InAppEnabled,
            SubscriptionReminderDays = pref.SubscriptionReminderDays,
            TaskReminderMinutes = pref.TaskReminderMinutes,
            DailySummaryEnabled = pref.DailySummaryEnabled,
            DailySummaryTime = pref.DailySummaryTime
        };
    }
}
