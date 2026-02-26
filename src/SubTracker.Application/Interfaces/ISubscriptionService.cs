using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Subscriptions;

namespace SubTracker.Application.Interfaces;

public interface ISubscriptionService
{
    Task<PaginatedResponse<SubscriptionResponseDto>> GetUserSubscriptionsAsync(string userId, int page, int pageSize);
    Task<SubscriptionResponseDto?> GetByIdAsync(int id, string userId);
    Task<SubscriptionResponseDto> CreateAsync(string userId, CreateSubscriptionDto dto);
    Task<SubscriptionResponseDto?> UpdateAsync(int id, string userId, UpdateSubscriptionDto dto);
    Task<bool> DeleteAsync(int id, string userId);
    Task<SubscriptionResponseDto?> MarkAsPaidAsync(int id, string userId, MarkAsPaidDto dto);
    Task<SubscriptionResponseDto?> PauseAsync(int id, string userId);
    Task<SubscriptionResponseDto?> ResumeAsync(int id, string userId);
    Task<bool> CancelAsync(int id, string userId, CancelSubscriptionDto dto);
    Task<List<CalendarEventDto>> GetCalendarDataAsync(string userId, int year, int month);
    Task<PaginatedResponse<SubscriptionResponseDto>> GetOverdueAsync(string userId, int page, int pageSize);
}
