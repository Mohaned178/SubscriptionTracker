namespace SubTracker.Application.DTOs.Budgets;

public class CreateBudgetDto
{
    public int CategoryId { get; set; }
    public decimal MonthlyLimit { get; set; }
    public decimal WarningThreshold { get; set; } = 80;
}

public class UpdateBudgetDto
{
    public decimal? MonthlyLimit { get; set; }
    public decimal? WarningThreshold { get; set; }
    public bool? IsActive { get; set; }
}

public class BudgetResponseDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryColor { get; set; }
    public string? CategoryIcon { get; set; }
    public decimal MonthlyLimit { get; set; }
    public decimal CurrentSpending { get; set; }
    public decimal RemainingBudget { get; set; }
    public double PercentageUsed { get; set; }
    public decimal WarningThreshold { get; set; }
    public bool IsActive { get; set; }
    public string Status { get; set; } = string.Empty; // "OnTrack", "Warning", "Critical", "Exceeded"
}

public class BudgetOverviewDto
{
    public decimal TotalBudget { get; set; }
    public decimal TotalSpending { get; set; }
    public decimal TotalRemaining { get; set; }
    public double OverallPercentage { get; set; }
    public List<BudgetResponseDto> Budgets { get; set; } = new();
}
