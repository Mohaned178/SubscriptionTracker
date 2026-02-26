using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SubTracker.Domain.Enums;

namespace SubTracker.Domain.Models;

public class TaskReminder
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int TaskId { get; set; }

    [ForeignKey(nameof(TaskId))]
    public UserTask Task { get; set; } = null!;

    public DateTime ReminderTime { get; set; }

    [Required]
    public ReminderChannel Channel { get; set; } = ReminderChannel.InApp;

    public bool IsSent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
