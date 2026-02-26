using SubTracker.Domain.Enums;

namespace SubTracker.Application.DTOs.Subscriptions;

public class CreateSubscriptionDto
{
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EGP";
    public BillingCycle BillingCycle { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public string? CompanyInfo { get; set; }
    public bool IsTrial { get; set; } = false;
    public DateTime? TrialEndDate { get; set; }
}

public class UpdateSubscriptionDto
{
    public string? Name { get; set; }
    public int? CategoryId { get; set; }
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public BillingCycle? BillingCycle { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public string? CompanyInfo { get; set; }
    public bool? IsTrial { get; set; }
    public DateTime? TrialEndDate { get; set; }
}

public class SubscriptionResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }
    public string? CategoryColor { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime NextBillingDate { get; set; }
    public DateTime? LastPaidDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int DaysOverdue { get; set; }
    public string? Notes { get; set; }
    public string? CompanyInfo { get; set; }
    public bool IsTrial { get; set; }
    public DateTime? TrialEndDate { get; set; }
    public int? TrialDaysRemaining { get; set; }
    public List<SubscriptionTagDto> Tags { get; set; } = new();
    public DateTime? PausedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public decimal? PreviousAmount { get; set; }
    public string? BudgetWarning { get; set; }
    public string? DuplicateWarning { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SubscriptionTagDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
}

public class CalendarEventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public string BackgroundColor { get; set; } = string.Empty;
    public string BorderColor { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }
}

public class MarkAsPaidDto
{
    public string? Notes { get; set; }
}

public class CancelSubscriptionDto
{
    public string? Reason { get; set; }
}
