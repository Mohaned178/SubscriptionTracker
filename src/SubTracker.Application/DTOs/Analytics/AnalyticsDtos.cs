namespace SubTracker.Application.DTOs.Analytics;

public class SpendingAnalyticsDto
{
    public List<MonthlySpendingDataDto> MonthlyData { get; set; } = new();
    public List<CategoryBreakdownDto> CategoryBreakdown { get; set; } = new();
    public decimal AverageMonthly { get; set; }
    public decimal HighestMonth { get; set; }
    public decimal LowestMonth { get; set; }
    public decimal TrendPercentage { get; set; }
}

public class MonthlySpendingDataDto
{
    public string Month { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public int SubscriptionCount { get; set; }
}

public class CategoryBreakdownDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryColor { get; set; }
    public string? CategoryIcon { get; set; }
    public decimal Amount { get; set; }
    public double Percentage { get; set; }
}

public class MonthComparisonDto
{
    public string Month1 { get; set; } = string.Empty;
    public string Month2 { get; set; } = string.Empty;
    public decimal Month1Total { get; set; }
    public decimal Month2Total { get; set; }
    public decimal Difference { get; set; }
    public double DifferencePercentage { get; set; }
    public List<CategoryComparisonDto> ByCategory { get; set; } = new();
}

public class CategoryComparisonDto
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal Month1Amount { get; set; }
    public decimal Month2Amount { get; set; }
    public decimal Difference { get; set; }
}

public class TaskAnalyticsDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public int OverdueTasks { get; set; }
    public double CompletionRate { get; set; }
    public List<DailyProductivityDto> DailyData { get; set; } = new();
}

public class DailyProductivityDto
{
    public string Date { get; set; } = string.Empty;
    public int Completed { get; set; }
    public int Created { get; set; }
}

public class SpendingTrendsDto
{
    public List<MonthlySpendingDataDto> Months { get; set; } = new();
    public decimal AverageMonthly { get; set; }
    public decimal TotalSpent { get; set; }
    public string TrendDirection { get; set; } = string.Empty; 
}
