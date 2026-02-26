using SubTracker.Application.DTOs.Budgets;
using SubTracker.Application.DTOs.Common;

namespace SubTracker.Application.Interfaces;

public interface IBudgetService
{
    Task<PaginatedResponse<BudgetResponseDto>> GetUserBudgetsAsync(string userId, int page = 1, int pageSize = 20);
    Task<BudgetOverviewDto> GetBudgetOverviewAsync(string userId);
    Task<BudgetResponseDto> CreateAsync(string userId, CreateBudgetDto dto);
    Task<BudgetResponseDto?> UpdateAsync(int id, string userId, UpdateBudgetDto dto);
    Task<bool> DeleteAsync(int id, string userId);
}
