using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class TaskReminderRepository : GenericRepository<TaskReminder>, ITaskReminderRepository
{
    public TaskReminderRepository(ApplicationDbContext context) : base(context) { }

    public async Task<TaskReminder?> GetWithTaskAsync(int reminderId, int taskId, string userId)
    {
        return await _dbSet
            .Include(r => r.Task)
            .FirstOrDefaultAsync(r => r.Id == reminderId && r.TaskId == taskId && r.Task.UserId == userId);
    }

    public async Task<List<TaskReminder>> GetPendingRemindersAsync(DateTime now, DateTime window)
    {
        return await _dbSet
            .Include(r => r.Task)
            .ThenInclude(t => t.User)
            .Where(r => !r.IsSent && r.ReminderTime >= now && r.ReminderTime <= window)
            .ToListAsync();
    }
}
