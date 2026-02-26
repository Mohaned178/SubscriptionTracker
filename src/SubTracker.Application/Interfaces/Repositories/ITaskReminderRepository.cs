using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface ITaskReminderRepository : IGenericRepository<TaskReminder>
{
    Task<TaskReminder?> GetWithTaskAsync(int reminderId, int taskId, string userId);
    Task<List<TaskReminder>> GetPendingRemindersAsync(DateTime now, DateTime window);
}
