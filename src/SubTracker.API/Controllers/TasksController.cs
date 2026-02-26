using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Tasks;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class TasksController : BaseApiController
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool? completed, [FromQuery] int? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _taskService.GetUserTasksAsync(GetUserId(), completed, categoryId, page, pageSize);
        return Ok(ApiResponse<PaginatedResponse<TaskResponseDto>>.SuccessResponse(result));
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetToday()
    {
        var result = await _taskService.GetTodayTasksAsync(GetUserId());
        return Ok(ApiResponse<List<TaskResponseDto>>.SuccessResponse(result));
    }

    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming([FromQuery] int days = 7)
    {
        var result = await _taskService.GetUpcomingTasksAsync(GetUserId(), days);
        return Ok(ApiResponse<List<TaskResponseDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _taskService.GetByIdAsync(id, GetUserId());
        if (result == null)
            return NotFound(ApiResponse<TaskResponseDto>.FailResponse("Task not found"));

        return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        var result = await _taskService.CreateAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<TaskResponseDto>.SuccessResponse(result, "Task created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        var result = await _taskService.UpdateAsync(id, GetUserId(), dto);
        if (result == null)
            return NotFound(ApiResponse<TaskResponseDto>.FailResponse("Task not found"));

        return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(result, "Task updated successfully"));
    }

    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var result = await _taskService.CompleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Task not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Task marked as completed"));
    }

    [HttpPatch("{id}/uncomplete")]
    public async Task<IActionResult> Uncomplete(int id)
    {
        var result = await _taskService.UncompleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Task not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Task marked as incomplete"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Task not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Task deleted successfully"));
    }

    [HttpPost("{id}/reminders")]
    public async Task<IActionResult> AddReminder(int id, [FromBody] CreateTaskReminderDto dto)
    {
        var result = await _taskService.AddReminderAsync(id, GetUserId(), dto);
        return CreatedAtAction(nameof(GetById), new { id },
            ApiResponse<TaskReminderDto>.SuccessResponse(result, "Reminder added successfully"));
    }

    [HttpDelete("{taskId}/reminders/{reminderId}")]
    public async Task<IActionResult> DeleteReminder(int taskId, int reminderId)
    {
        var result = await _taskService.DeleteReminderAsync(taskId, reminderId, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Reminder not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Reminder deleted successfully"));
    }
}
