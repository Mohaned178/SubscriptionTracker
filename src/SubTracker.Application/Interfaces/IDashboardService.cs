using SubTracker.Application.DTOs.Dashboard;

namespace SubTracker.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(string userId);
}
