using SubTracker.Application.DTOs.Analytics;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;

namespace SubTracker.Application.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public AnalyticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SpendingAnalyticsDto> GetSpendingAnalyticsAsync(string userId, int months = 12)
    {
        var startDate = DateTime.UtcNow.AddMonths(-months);
        var history = await _unitOfWork.SubscriptionHistories.GetByUserAndDateRangeAsync(userId, startDate, DateTime.UtcNow);

        var monthlyData = history
            .GroupBy(h => new { h.PaidDate.Year, h.PaidDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlySpendingDataDto
            {
                Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                Total = g.Sum(h => h.Amount),
                SubscriptionCount = g.Select(h => h.SubscriptionId).Distinct().Count()
            })
            .ToList();

        var subscriptions = await _unitOfWork.Subscriptions.GetUserSubscriptionsWithCategoryAndTagsAsync(userId);

        var totalMonthly = subscriptions.Sum(s =>
            BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));

        var categoryBreakdown = subscriptions
            .GroupBy(s => new { s.CategoryId, s.Category.Name, s.Category.Color, s.Category.Icon })
            .Select(g =>
            {
                var catAmount = g.Sum(s => BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));
                return new CategoryBreakdownDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    CategoryColor = g.Key.Color,
                    CategoryIcon = g.Key.Icon,
                    Amount = Math.Round(catAmount, 2),
                    Percentage = totalMonthly > 0 ? Math.Round((double)(catAmount / totalMonthly) * 100, 1) : 0
                };
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        var monthlyTotals = monthlyData.Select(m => m.Total).ToList();

        return new SpendingAnalyticsDto
        {
            MonthlyData = monthlyData,
            CategoryBreakdown = categoryBreakdown,
            AverageMonthly = monthlyTotals.Any() ? Math.Round(monthlyTotals.Average(), 2) : 0,
            HighestMonth = monthlyTotals.Any() ? monthlyTotals.Max() : 0,
            LowestMonth = monthlyTotals.Any() ? monthlyTotals.Min() : 0,
            TrendPercentage = CalculateTrend(monthlyTotals)
        };
    }

    public async Task<MonthComparisonDto> CompareMonthsAsync(string userId, int year1, int month1, int year2, int month2)
    {
        var start1 = new DateTime(year1, month1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end1 = start1.AddMonths(1);
        var start2 = new DateTime(year2, month2, 1, 0, 0, 0, DateTimeKind.Utc);
        var end2 = start2.AddMonths(1);

        var history1 = await _unitOfWork.SubscriptionHistories.GetByUserAndDateRangeAsync(userId, start1, end1);
        var history2 = await _unitOfWork.SubscriptionHistories.GetByUserAndDateRangeAsync(userId, start2, end2);

        var total1 = history1.Sum(h => h.Amount);
        var total2 = history2.Sum(h => h.Amount);

        var allCategories = history1.Select(h => h.Subscription.Category?.Name ?? "Uncategorized")
            .Union(history2.Select(h => h.Subscription.Category?.Name ?? "Uncategorized"))
            .Distinct()
            .ToList();

        var byCategory = allCategories.Select(cat => new CategoryComparisonDto
        {
            CategoryName = cat,
            Month1Amount = history1.Where(h => (h.Subscription.Category?.Name ?? "Uncategorized") == cat).Sum(h => h.Amount),
            Month2Amount = history2.Where(h => (h.Subscription.Category?.Name ?? "Uncategorized") == cat).Sum(h => h.Amount),
            Difference = history2.Where(h => (h.Subscription.Category?.Name ?? "Uncategorized") == cat).Sum(h => h.Amount)
                       - history1.Where(h => (h.Subscription.Category?.Name ?? "Uncategorized") == cat).Sum(h => h.Amount)
        }).ToList();

        return new MonthComparisonDto
        {
            Month1 = start1.ToString("MMM yyyy"),
            Month2 = start2.ToString("MMM yyyy"),
            Month1Total = total1,
            Month2Total = total2,
            Difference = total2 - total1,
            DifferencePercentage = total1 > 0 ? Math.Round((double)((total2 - total1) / total1) * 100, 1) : 0,
            ByCategory = byCategory
        };
    }

    public async Task<TaskAnalyticsDto> GetTaskAnalyticsAsync(string userId, int days = 30)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        var today = DateTime.UtcNow.Date;

        var tasks = await _unitOfWork.UserTasks.GetByUserAndDateRangeAsync(userId, startDate);

        var completed = tasks.Count(t => t.IsCompleted);
        var pending = tasks.Count(t => !t.IsCompleted && t.DueDate.Date >= today);
        var overdue = tasks.Count(t => !t.IsCompleted && t.DueDate.Date < today);

        var dailyData = Enumerable.Range(0, days)
            .Select(i => startDate.AddDays(i).Date)
            .Select(date => new DailyProductivityDto
            {
                Date = date.ToString("MMM dd"),
                Completed = tasks.Count(t => t.CompletedAt.HasValue && t.CompletedAt.Value.Date == date),
                Created = tasks.Count(t => t.CreatedAt.Date == date)
            })
            .ToList();

        return new TaskAnalyticsDto
        {
            TotalTasks = tasks.Count,
            CompletedTasks = completed,
            PendingTasks = pending,
            OverdueTasks = overdue,
            CompletionRate = tasks.Count > 0 ? Math.Round((double)completed / tasks.Count * 100, 1) : 0,
            DailyData = dailyData
        };
    }

    public async Task<SpendingTrendsDto> GetSpendingTrendsAsync(string userId, int months = 6)
    {
        var startDate = DateTime.UtcNow.AddMonths(-months);
        var history = await _unitOfWork.SubscriptionHistories.GetByUserAndDateRangeAsync(userId, startDate, DateTime.UtcNow);

        var monthlyData = history
            .GroupBy(h => new { h.PaidDate.Year, h.PaidDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlySpendingDataDto
            {
                Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                Total = g.Sum(h => h.Amount),
                SubscriptionCount = g.Select(h => h.SubscriptionId).Distinct().Count()
            })
            .ToList();

        var totals = monthlyData.Select(m => m.Total).ToList();
        var trend = CalculateTrend(totals);

        return new SpendingTrendsDto
        {
            Months = monthlyData,
            AverageMonthly = totals.Any() ? Math.Round(totals.Average(), 2) : 0,
            TotalSpent = totals.Sum(),
            TrendDirection = trend > 2 ? "increasing" : trend < -2 ? "decreasing" : "stable"
        };
    }

    public async Task<CancellationSavingsDto> GetCancellationSavingsAsync(string userId)
    {
        var cancelled = await _unitOfWork.Subscriptions.FindAsync(s =>
            s.UserId == userId && s.Status == SubscriptionStatus.Cancelled);

        var items = cancelled.Select(s => new CancelledSubscriptionDto
        {
            Id = s.Id,
            Name = s.Name,
            Amount = s.Amount,
            Currency = s.Currency,
            BillingCycle = s.BillingCycle.ToString(),
            MonthlyEquivalent = BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle),
            CancelledAt = s.CancelledAt,
            CancellationReason = s.CancellationReason
        }).ToList();

        var totalMonthly = items.Sum(i => i.MonthlyEquivalent);

        return new CancellationSavingsDto
        {
            TotalMonthlySavings = Math.Round(totalMonthly, 2),
            TotalAnnualSavings = Math.Round(totalMonthly * 12, 2),
            CancelledCount = items.Count,
            CancelledSubscriptions = items
        };
    }

    public async Task<SpendingForecastDto> GetSpendingForecastAsync(string userId, int months = 6)
    {
        var activeSubscriptions = await _unitOfWork.Subscriptions.FindAsync(s =>
            s.UserId == userId
            && s.Status != SubscriptionStatus.Cancelled
            && s.Status != SubscriptionStatus.Paused);

        var forecastMonths = new List<ForecastMonthDto>();
        var today = DateTime.UtcNow;

        for (int i = 0; i < months; i++)
        {
            var monthStart = new DateTime(today.Year, today.Month, 1).AddMonths(i);
            var monthEnd = monthStart.AddMonths(1);
            decimal monthTotal = 0;
            int dueCount = 0;

            foreach (var sub in activeSubscriptions)
            {
                var nextBilling = sub.NextBillingDate;
                while (nextBilling < monthStart)
                    nextBilling = BillingDateCalculator.CalculateNextBillingDate(nextBilling, sub.BillingCycle);

                while (nextBilling >= monthStart && nextBilling < monthEnd)
                {
                    monthTotal += sub.Amount;
                    dueCount++;
                    nextBilling = BillingDateCalculator.CalculateNextBillingDate(nextBilling, sub.BillingCycle);
                }
            }

            forecastMonths.Add(new ForecastMonthDto
            {
                Month = monthStart.ToString("MMM yyyy"),
                ProjectedAmount = Math.Round(monthTotal, 2),
                DueSubscriptionCount = dueCount
            });
        }

        var totalProjected = forecastMonths.Sum(m => m.ProjectedAmount);

        return new SpendingForecastDto
        {
            Months = forecastMonths,
            TotalProjected = totalProjected,
            AverageMonthly = months > 0 ? Math.Round(totalProjected / months, 2) : 0,
            ActiveSubscriptionCount = activeSubscriptions.Count
        };
    }

    private static decimal CalculateTrend(List<decimal> monthlyTotals)
    {
        if (monthlyTotals.Count < 2) return 0;
        var recent = monthlyTotals.TakeLast(3).Average();
        var older = monthlyTotals.Take(3).Average();
        return older > 0 ? Math.Round((decimal)((recent - older) / older) * 100, 1) : 0;
    }
}
