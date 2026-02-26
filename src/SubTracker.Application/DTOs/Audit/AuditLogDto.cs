namespace SubTracker.Application.DTOs.Audit;

public class AuditLogResponseDto
{
    public int Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Changes { get; set; }
    public DateTime Timestamp { get; set; }
}
