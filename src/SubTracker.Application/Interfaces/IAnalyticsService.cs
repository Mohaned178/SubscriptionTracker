using SubTracker.Application.DTOs.Analytics;

namespace SubTracker.Application.Interfaces;

public interface IAnalyticsService
{
    Task<SpendingAnalyticsDto> GetSpendingAnalyticsAsync(string userId, int months = 12);
    Task<MonthComparisonDto> CompareMonthsAsync(string userId, int year1, int month1, int year2, int month2);
    Task<TaskAnalyticsDto> GetTaskAnalyticsAsync(string userId, int days = 30);
    Task<SpendingTrendsDto> GetSpendingTrendsAsync(string userId, int months = 6);
    Task<CancellationSavingsDto> GetCancellationSavingsAsync(string userId);
    Task<SpendingForecastDto> GetSpendingForecastAsync(string userId, int months = 6);
}
