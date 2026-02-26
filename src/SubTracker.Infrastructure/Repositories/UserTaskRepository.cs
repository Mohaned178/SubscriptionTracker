using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class UserTaskRepository : GenericRepository<UserTask>, IUserTaskRepository
{
    public UserTaskRepository(ApplicationDbContext context) : base(context) { }

    public async Task<(List<UserTask> Items, int TotalCount)> GetUserTasksPaginatedAsync(string userId, bool? completed, int? categoryId, int page, int pageSize)
    {
        var query = _dbSet
            .Include(t => t.Category)
            .Include(t => t.Reminders)
            .Where(t => t.UserId == userId);

        if (completed.HasValue)
            query = query.Where(t => t.IsCompleted == completed.Value);
        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId.Value);

        var orderedQuery = query.OrderBy(t => t.IsCompleted).ThenBy(t => t.DueDate);
        var totalCount = await orderedQuery.CountAsync();
        var items = await orderedQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }

    public async Task<List<UserTask>> GetTodayTasksAsync(string userId, DateTime today)
    {
        return await _dbSet
            .Include(t => t.Category)
            .Include(t => t.Reminders)
            .Where(t => t.UserId == userId && t.DueDate.Date == today)
            .OrderBy(t => t.IsCompleted).ThenBy(t => t.Priority)
            .ToListAsync();
    }

    public async Task<List<UserTask>> GetUpcomingTasksAsync(string userId, DateTime today, DateTime endDate)
    {
        return await _dbSet
            .Include(t => t.Category)
            .Include(t => t.Reminders)
            .Where(t => t.UserId == userId && !t.IsCompleted && t.DueDate.Date >= today && t.DueDate.Date <= endDate)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async Task<UserTask?> GetWithCategoryAndRemindersAsync(int id, string userId)
    {
        return await _dbSet
            .Include(t => t.Category)
            .Include(t => t.Reminders)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<UserTask?> GetByIdAndUserAsync(int id, string userId)
    {
        return await _dbSet.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<List<UserTask>> GetByUserAndDateRangeAsync(string userId, DateTime startDate)
    {
        return await _dbSet
            .Where(t => t.UserId == userId && t.CreatedAt >= startDate)
            .ToListAsync();
    }

    public async Task LoadCategoryAsync(UserTask task)
    {
        await _context.Entry(task).Reference(t => t.Category).LoadAsync();
    }
}
