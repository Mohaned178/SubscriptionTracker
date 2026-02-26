using SubTracker.Application.DTOs.Audit;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogAsync(string userId, string entityType, int entityId, string action, string? changes = null)
    {
        var log = new AuditLog
        {
            UserId = userId,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Changes = changes,
            Timestamp = DateTime.UtcNow
        };

        await _unitOfWork.AuditLogs.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<PaginatedResponse<AuditLogResponseDto>> GetUserAuditLogAsync(string userId, int page, int pageSize)
    {
        var (items, totalCount) = await _unitOfWork.AuditLogs.GetUserLogsPaginatedAsync(userId, page, pageSize);

        return new PaginatedResponse<AuditLogResponseDto>
        {
            Items = items.Select(a => new AuditLogResponseDto
            {
                Id = a.Id,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                Action = a.Action,
                Changes = a.Changes,
                Timestamp = a.Timestamp
            }).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
