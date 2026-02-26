using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Enums;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Jobs;


public class SubscriptionJobs
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;

    public SubscriptionJobs(ApplicationDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }


    public async Task CheckUpcomingSubscriptionsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var threeDaysFromNow = today.AddDays(3);

        var subscriptions = await _context.Subscriptions
            .Include(s => s.User)
            .Where(s => s.NextBillingDate.Date <= threeDaysFromNow
                && s.Status != SubscriptionStatus.Paused
                && s.Status != SubscriptionStatus.Cancelled)
            .ToListAsync();

        foreach (var sub in subscriptions)
        {
            var status = BillingDateCalculator.CalculateStatus(sub.NextBillingDate, sub.LastPaidDate);

            switch (status)
            {
                case SubscriptionStatus.DueToday:
                    await _notificationService.CreateNotificationAsync(
                        sub.UserId,
                        sub.Id,
                        $"💳 '{sub.Name}' payment of {sub.Amount} {sub.Currency} is due TODAY!",
                        NotificationType.DueToday);
                    break;

                case SubscriptionStatus.DueSoon:
                    var daysUntilDue = (sub.NextBillingDate.Date - today).Days;
                    await _notificationService.CreateNotificationAsync(
                        sub.UserId,
                        sub.Id,
                        $"⏰ '{sub.Name}' payment of {sub.Amount} {sub.Currency} is due in {daysUntilDue} day(s).",
                        NotificationType.DueSoon);
                    break;

                case SubscriptionStatus.Overdue:
                    var daysOverdue = BillingDateCalculator.GetDaysOverdue(sub.NextBillingDate);
                    await _notificationService.CreateNotificationAsync(
                        sub.UserId,
                        sub.Id,
                        $"🚨 '{sub.Name}' payment of {sub.Amount} {sub.Currency} is {daysOverdue} day(s) overdue!",
                        NotificationType.Overdue);
                    break;
            }

            sub.Status = status;
        }

        var tomorrow = today.AddDays(1);
        var expiringTrials = await _context.Subscriptions
            .Where(s => s.IsTrial && s.TrialEndDate.HasValue
                && s.TrialEndDate.Value.Date >= today
                && s.TrialEndDate.Value.Date <= tomorrow)
            .ToListAsync();

        foreach (var trial in expiringTrials)
        {
            var daysLeft = (trial.TrialEndDate!.Value.Date - today).Days;
            var urgency = daysLeft == 0 ? "expires TODAY" : "expires TOMORROW";
            await _notificationService.CreateNotificationAsync(
                trial.UserId,
                trial.Id,
                $"⚠️ Free trial for '{trial.Name}' {urgency}! Cancel now to avoid being charged {trial.Amount} {trial.Currency}.",
                NotificationType.DueToday);
        }

        await _context.SaveChangesAsync();
    }


    public async Task UpdateNextBillingDatesAsync()
    {
        var today = DateTime.UtcNow.Date;

        var paidPastDueSubscriptions = await _context.Subscriptions
            .Where(s => s.NextBillingDate.Date < today
                        && s.LastPaidDate.HasValue
                        && s.LastPaidDate.Value.Date >= s.NextBillingDate.Date
                        && s.Status != SubscriptionStatus.Paused
                        && s.Status != SubscriptionStatus.Cancelled)
            .ToListAsync();

        foreach (var sub in paidPastDueSubscriptions)
        {
            while (sub.NextBillingDate.Date <= today)
            {
                sub.NextBillingDate = BillingDateCalculator.CalculateNextBillingDate(
                    sub.NextBillingDate, sub.BillingCycle);
            }

            sub.Status = SubscriptionStatus.Active;
            sub.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }
}
