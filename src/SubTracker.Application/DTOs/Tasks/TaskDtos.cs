using SubTracker.Domain.Enums;

namespace SubTracker.Application.DTOs.Tasks;

public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskFrequency Frequency { get; set; } = TaskFrequency.OneTime;
    public DateTime DueDate { get; set; }
}

public class UpdateTaskDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public TaskPriority? Priority { get; set; }
    public TaskFrequency? Frequency { get; set; }
    public DateTime? DueDate { get; set; }
}

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryIcon { get; set; }
    public string? CategoryColor { get; set; }
    public TaskPriority Priority { get; set; }
    public string PriorityName => Priority.ToString();
    public TaskFrequency Frequency { get; set; }
    public string FrequencyName => Frequency.ToString();
    public DateTime DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsOverdue => !IsCompleted && DueDate.Date < DateTime.UtcNow.Date;
    public int? DaysUntilDue => IsCompleted ? null : (int)(DueDate.Date - DateTime.UtcNow.Date).TotalDays;
    public DateTime CreatedAt { get; set; }
    public List<TaskReminderDto> Reminders { get; set; } = new();
}

public class TaskReminderDto
{
    public int Id { get; set; }
    public DateTime ReminderTime { get; set; }
    public ReminderChannel Channel { get; set; }
    public bool IsSent { get; set; }
}

public class CreateTaskReminderDto
{
    public DateTime ReminderTime { get; set; }
    public ReminderChannel Channel { get; set; } = ReminderChannel.InApp;
}
