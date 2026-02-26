using SubTracker.Application.DTOs.Dashboard;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;

namespace SubTracker.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(string userId)
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetUserSubscriptionsWithCategoryAndTagsAsync(userId);

        foreach (var sub in subscriptions)
        {
            sub.Status = BillingDateCalculator.CalculateStatus(sub.NextBillingDate, sub.LastPaidDate);
        }

        var totalMonthly = subscriptions.Sum(s =>
            BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));
        var totalYearly = totalMonthly * 12;

        var activeCount = subscriptions.Count(s => s.Status != SubscriptionStatus.Paid);
        var overdueCount = subscriptions.Count(s => s.Status == SubscriptionStatus.Overdue);

        var categorySpending = subscriptions
            .GroupBy(s => new { s.CategoryId, s.Category.Name, s.Category.Icon, s.Category.Color })
            .Select(g => new CategorySpendingDto
            {
                CategoryId = g.Key.CategoryId,
                CategoryName = g.Key.Name,
                CategoryIcon = g.Key.Icon,
                CategoryColor = g.Key.Color,
                TotalAmount = g.Sum(s => BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle)),
                SubscriptionCount = g.Count()
            })
            .OrderByDescending(c => c.TotalAmount)
            .ToList();

        var today = DateTime.UtcNow.Date;
        var thirtyDaysLater = today.AddDays(30);
        var upcoming = subscriptions
            .Where(s => s.NextBillingDate.Date >= today && s.NextBillingDate.Date <= thirtyDaysLater)
            .OrderBy(s => s.NextBillingDate)
            .Select(s => new UpcomingPaymentDto
            {
                SubscriptionId = s.Id,
                SubscriptionName = s.Name,
                Amount = s.Amount,
                Currency = s.Currency,
                NextBillingDate = s.NextBillingDate,
                DaysUntilDue = (int)(s.NextBillingDate.Date - today).TotalDays,
                CategoryIcon = s.Category.Icon
            })
            .ToList();

        return new DashboardSummaryDto
        {
            TotalMonthlySpending = Math.Round(totalMonthly, 2),
            TotalYearlySpending = Math.Round(totalYearly, 2),
            ActiveSubscriptionsCount = activeCount,
            OverdueCount = overdueCount,
            SpendingByCategory = categorySpending,
            UpcomingPayments = upcoming
        };
    }
}
