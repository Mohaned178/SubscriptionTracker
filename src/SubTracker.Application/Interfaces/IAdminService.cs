using SubTracker.Application.DTOs.Admin;
using SubTracker.Application.DTOs.Common;

namespace SubTracker.Application.Interfaces;

public interface IAdminService
{
    Task<List<AdminUserDto>> GetAllUsersAsync();
    Task<AdminUserDetailDto?> GetUserDetailAsync(string userId);
    Task<bool> ToggleUserActiveAsync(string userId);
    Task<bool> AssignRoleAsync(string userId, string role);
    Task<AdminStatisticsDto> GetStatisticsAsync();
    Task<PaginatedResponse<SubscriptionAdminDto>> GetAllSubscriptionsAsync(int page, int pageSize);
}

public class SubscriptionAdminDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime NextBillingDate { get; set; }
}
