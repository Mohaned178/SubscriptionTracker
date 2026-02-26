using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface IBudgetRepository : IGenericRepository<Budget>
{
    Task<List<Budget>> GetUserBudgetsWithCategoryAsync(string userId);
    Task<Budget?> GetByIdAndUserWithCategoryAsync(int id, string userId);
    Task<Budget?> GetByIdAndUserAsync(int id, string userId);
    Task<Budget?> GetActiveByUserAndCategoryAsync(string userId, int categoryId);
    Task<List<Budget>> GetAllActiveWithCategoryAsync();
    Task LoadCategoryAsync(Budget budget);
}
