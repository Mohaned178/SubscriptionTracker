using System.ComponentModel.DataAnnotations;

namespace SubTracker.Application.DTOs.Tags;

public class CreateTagDto
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(7)]
    public string? Color { get; set; }
}

public class UpdateTagDto
{
    [MaxLength(50)]
    public string? Name { get; set; }

    [MaxLength(7)]
    public string? Color { get; set; }
}

public class TagResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int SubscriptionCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AssignTagDto
{
    [Required]
    public int TagId { get; set; }
}
