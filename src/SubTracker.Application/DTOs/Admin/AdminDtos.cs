namespace SubTracker.Application.DTOs.Admin;

public class AdminUserDto
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SubscriptionCount { get; set; }
    public decimal MonthlySpending { get; set; }
    public bool IsActive { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AdminUserDetailDto : AdminUserDto
{
    public int ActiveSubscriptions { get; set; }
    public int OverdueSubscriptions { get; set; }
    public decimal TotalSpending { get; set; }
    public List<string> SubscriptionNames { get; set; } = new();
}

public class AssignRoleDto
{
    public string Role { get; set; } = string.Empty;
}

public class AdminStatisticsDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalSubscriptions { get; set; }
    public decimal TotalMonthlyRevenue { get; set; }
    public double AverageSubscriptionsPerUser { get; set; }
    public List<PopularCategoryDto> MostPopularCategories { get; set; } = new();
    public List<UserGrowthDto> UserGrowth { get; set; } = new();
}

public class PopularCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class UserGrowthDto
{
    public string Month { get; set; } = string.Empty;
    public int Count { get; set; }
}
