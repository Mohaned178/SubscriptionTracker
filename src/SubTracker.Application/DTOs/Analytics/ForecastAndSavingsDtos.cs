namespace SubTracker.Application.DTOs.Analytics;

public class CancellationSavingsDto
{
    public decimal TotalMonthlySavings { get; set; }
    public decimal TotalAnnualSavings { get; set; }
    public int CancelledCount { get; set; }
    public List<CancelledSubscriptionDto> CancelledSubscriptions { get; set; } = new();
}

public class CancelledSubscriptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = string.Empty;
    public decimal MonthlyEquivalent { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
}

public class SpendingForecastDto
{
    public List<ForecastMonthDto> Months { get; set; } = new();
    public decimal TotalProjected { get; set; }
    public decimal AverageMonthly { get; set; }
    public int ActiveSubscriptionCount { get; set; }
}

public class ForecastMonthDto
{
    public string Month { get; set; } = string.Empty;
    public decimal ProjectedAmount { get; set; }
    public int DueSubscriptionCount { get; set; }
}
