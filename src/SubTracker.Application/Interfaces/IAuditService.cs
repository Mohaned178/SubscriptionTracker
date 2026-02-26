using SubTracker.Application.DTOs.Audit;
using SubTracker.Application.DTOs.Common;

namespace SubTracker.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(string userId, string entityType, int entityId, string action, string? changes = null);
    Task<PaginatedResponse<AuditLogResponseDto>> GetUserAuditLogAsync(string userId, int page, int pageSize);
}
