using SubTracker.Domain.Enums;

namespace SubTracker.Application.Helpers;


public static class BillingDateCalculator
{

    public static DateTime CalculateNextBillingDate(DateTime fromDate, BillingCycle cycle)
    {
        return cycle switch
        {
            BillingCycle.Weekly => fromDate.AddDays(7),
            BillingCycle.Monthly => fromDate.AddMonths(1),
            BillingCycle.BiMonthly => fromDate.AddMonths(2),
            BillingCycle.Quarterly => fromDate.AddMonths(3),
            BillingCycle.SemiAnnually => fromDate.AddMonths(6),
            BillingCycle.Annually => fromDate.AddYears(1),
            _ => fromDate.AddMonths(1)
        };
    }


    public static SubscriptionStatus CalculateStatus(DateTime nextBillingDate, DateTime? lastPaidDate, SubscriptionStatus? currentStatus = null)
    {

        if (currentStatus == SubscriptionStatus.Paused) return SubscriptionStatus.Paused;
        if (currentStatus == SubscriptionStatus.Cancelled) return SubscriptionStatus.Cancelled;

        var today = DateTime.UtcNow.Date;
        var nextDate = nextBillingDate.Date;


        if (lastPaidDate.HasValue && lastPaidDate.Value.Date >= nextDate)
            return SubscriptionStatus.Paid;

        if (nextDate < today)
            return SubscriptionStatus.Overdue;

        if (nextDate == today)
            return SubscriptionStatus.DueToday;

        if ((nextDate - today).TotalDays <= 3)
            return SubscriptionStatus.DueSoon;

        return SubscriptionStatus.Active;
    }


    public static int GetDaysOverdue(DateTime nextBillingDate)
    {
        var days = (DateTime.UtcNow.Date - nextBillingDate.Date).Days;
        return days > 0 ? days : 0;
    }


    public static decimal GetMonthlyEquivalent(decimal amount, BillingCycle cycle)
    {
        return cycle switch
        {
            BillingCycle.Weekly => amount * 52m / 12m,
            BillingCycle.Monthly => amount,
            BillingCycle.BiMonthly => amount / 2m,
            BillingCycle.Quarterly => amount / 3m,
            BillingCycle.SemiAnnually => amount / 6m,
            BillingCycle.Annually => amount / 12m,
            _ => amount
        };
    }
}
