using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface IAuditLogRepository : IGenericRepository<AuditLog>
{
    Task<(List<AuditLog> Items, int TotalCount)> GetUserLogsPaginatedAsync(string userId, int page, int pageSize);
}
