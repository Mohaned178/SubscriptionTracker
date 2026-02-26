using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface IUserTaskRepository : IGenericRepository<UserTask>
{
    Task<(List<UserTask> Items, int TotalCount)> GetUserTasksPaginatedAsync(string userId, bool? completed, int? categoryId, int page, int pageSize);
    Task<List<UserTask>> GetTodayTasksAsync(string userId, DateTime today);
    Task<List<UserTask>> GetUpcomingTasksAsync(string userId, DateTime today, DateTime endDate);
    Task<UserTask?> GetWithCategoryAndRemindersAsync(int id, string userId);
    Task<UserTask?> GetByIdAndUserAsync(int id, string userId);
    Task<List<UserTask>> GetByUserAndDateRangeAsync(string userId, DateTime startDate);
    Task LoadCategoryAsync(UserTask task);
}
