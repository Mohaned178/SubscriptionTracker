namespace SubTracker.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public decimal TotalMonthlySpending { get; set; }
    public decimal TotalYearlySpending { get; set; }
    public int ActiveSubscriptionsCount { get; set; }
    public int OverdueCount { get; set; }
    public List<CategorySpendingDto> SpendingByCategory { get; set; } = new();
    public List<UpcomingPaymentDto> UpcomingPayments { get; set; } = new();
}

public class CategorySpendingDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }
    public string? CategoryColor { get; set; }
    public decimal TotalAmount { get; set; }
    public int SubscriptionCount { get; set; }
}

public class UpcomingPaymentDto
{
    public int SubscriptionId { get; set; }
    public string SubscriptionName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime NextBillingDate { get; set; }
    public int DaysUntilDue { get; set; }
    public string? CategoryIcon { get; set; }
}
