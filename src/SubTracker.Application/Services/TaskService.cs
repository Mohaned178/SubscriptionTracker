using AutoMapper;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Tasks;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedResponse<TaskResponseDto>> GetUserTasksAsync(string userId, bool? completed = null, int? categoryId = null, int page = 1, int pageSize = 20)
    {
        var (tasks, totalCount) = await _unitOfWork.UserTasks.GetUserTasksPaginatedAsync(userId, completed, categoryId, page, pageSize);

        return new PaginatedResponse<TaskResponseDto>
        {
            Items = _mapper.Map<List<TaskResponseDto>>(tasks),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<TaskResponseDto>> GetTodayTasksAsync(string userId)
    {
        var today = DateTime.UtcNow.Date;
        var tasks = await _unitOfWork.UserTasks.GetTodayTasksAsync(userId, today);
        return _mapper.Map<List<TaskResponseDto>>(tasks);
    }

    public async Task<List<TaskResponseDto>> GetUpcomingTasksAsync(string userId, int days = 7)
    {
        var today = DateTime.UtcNow.Date;
        var endDate = today.AddDays(days);
        var tasks = await _unitOfWork.UserTasks.GetUpcomingTasksAsync(userId, today, endDate);
        return _mapper.Map<List<TaskResponseDto>>(tasks);
    }

    public async Task<TaskResponseDto?> GetByIdAsync(int id, string userId)
    {
        var task = await _unitOfWork.UserTasks.GetWithCategoryAndRemindersAsync(id, userId);
        return task == null ? null : _mapper.Map<TaskResponseDto>(task);
    }

    public async Task<TaskResponseDto> CreateAsync(string userId, CreateTaskDto dto)
    {
        var task = _mapper.Map<UserTask>(dto);
        task.UserId = userId;
        task.CreatedAt = DateTime.UtcNow;
        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.UserTasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        await _unitOfWork.UserTasks.LoadCategoryAsync(task);
        return _mapper.Map<TaskResponseDto>(task);
    }

    public async Task<TaskResponseDto?> UpdateAsync(int id, string userId, UpdateTaskDto dto)
    {
        var task = await _unitOfWork.UserTasks.GetWithCategoryAndRemindersAsync(id, userId);
        if (task == null) return null;

        if (dto.Title != null) task.Title = dto.Title;
        if (dto.Description != null) task.Description = dto.Description;
        if (dto.CategoryId.HasValue) task.CategoryId = dto.CategoryId.Value;
        if (dto.Priority.HasValue) task.Priority = dto.Priority.Value;
        if (dto.Frequency.HasValue) task.Frequency = dto.Frequency.Value;
        if (dto.DueDate.HasValue) task.DueDate = dto.DueDate.Value;

        task.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        if (dto.CategoryId.HasValue)
            await _unitOfWork.UserTasks.LoadCategoryAsync(task);

        return _mapper.Map<TaskResponseDto>(task);
    }

    public async Task<bool> CompleteAsync(int id, string userId)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAndUserAsync(id, userId);
        if (task == null) return false;

        task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;
        task.UpdatedAt = DateTime.UtcNow;

        if (task.Frequency != TaskFrequency.OneTime)
        {
            var nextTask = new UserTask
            {
                UserId = task.UserId,
                Title = task.Title,
                Description = task.Description,
                CategoryId = task.CategoryId,
                Priority = task.Priority,
                Frequency = task.Frequency,
                DueDate = CalculateNextDueDate(task.DueDate, task.Frequency),
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.UserTasks.AddAsync(nextTask);
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UncompleteAsync(int id, string userId)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAndUserAsync(id, userId);
        if (task == null) return false;

        task.IsCompleted = false;
        task.CompletedAt = null;
        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAndUserAsync(id, userId);
        if (task == null) return false;

        _unitOfWork.UserTasks.Remove(task);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<TaskReminderDto> AddReminderAsync(int taskId, string userId, CreateTaskReminderDto dto)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAndUserAsync(taskId, userId);
        if (task == null)
            throw new InvalidOperationException("Task not found");

        var reminder = _mapper.Map<TaskReminder>(dto);
        reminder.TaskId = taskId;
        reminder.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.TaskReminders.AddAsync(reminder);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TaskReminderDto>(reminder);
    }

    public async Task<bool> DeleteReminderAsync(int taskId, int reminderId, string userId)
    {
        var reminder = await _unitOfWork.TaskReminders.GetWithTaskAsync(reminderId, taskId, userId);
        if (reminder == null) return false;

        _unitOfWork.TaskReminders.Remove(reminder);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static DateTime CalculateNextDueDate(DateTime currentDueDate, TaskFrequency frequency)
    {
        return frequency switch
        {
            TaskFrequency.Daily => currentDueDate.AddDays(1),
            TaskFrequency.Weekly => currentDueDate.AddDays(7),
            TaskFrequency.Monthly => currentDueDate.AddMonths(1),
            _ => currentDueDate.AddDays(1)
        };
    }
}
