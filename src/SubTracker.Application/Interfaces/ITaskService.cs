using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Tasks;

namespace SubTracker.Application.Interfaces;

public interface ITaskService
{
    Task<PaginatedResponse<TaskResponseDto>> GetUserTasksAsync(string userId, bool? completed = null, int? categoryId = null, int page = 1, int pageSize = 20);
    Task<List<TaskResponseDto>> GetTodayTasksAsync(string userId);
    Task<List<TaskResponseDto>> GetUpcomingTasksAsync(string userId, int days = 7);
    Task<TaskResponseDto?> GetByIdAsync(int id, string userId);
    Task<TaskResponseDto> CreateAsync(string userId, CreateTaskDto dto);
    Task<TaskResponseDto?> UpdateAsync(int id, string userId, UpdateTaskDto dto);
    Task<bool> CompleteAsync(int id, string userId);
    Task<bool> UncompleteAsync(int id, string userId);
    Task<bool> DeleteAsync(int id, string userId);
    Task<TaskReminderDto> AddReminderAsync(int taskId, string userId, CreateTaskReminderDto dto);
    Task<bool> DeleteReminderAsync(int taskId, int reminderId, string userId);
}
