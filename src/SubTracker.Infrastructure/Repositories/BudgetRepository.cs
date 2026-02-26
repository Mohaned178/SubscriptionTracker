using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class BudgetRepository : GenericRepository<Budget>, IBudgetRepository
{
    public BudgetRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<Budget>> GetUserBudgetsWithCategoryAsync(string userId)
    {
        return await _dbSet.Include(b => b.Category).Where(b => b.UserId == userId).ToListAsync();
    }

    public async Task<Budget?> GetByIdAndUserWithCategoryAsync(int id, string userId)
    {
        return await _dbSet.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
    }

    public async Task<Budget?> GetByIdAndUserAsync(int id, string userId)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
    }

    public async Task<Budget?> GetActiveByUserAndCategoryAsync(string userId, int categoryId)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.UserId == userId && b.CategoryId == categoryId && b.IsActive);
    }

    public async Task<List<Budget>> GetAllActiveWithCategoryAsync()
    {
        return await _dbSet.Include(b => b.Category).Where(b => b.IsActive).ToListAsync();
    }

    public async Task LoadCategoryAsync(Budget budget)
    {
        await _context.Entry(budget).Reference(b => b.Category).LoadAsync();
    }
}
