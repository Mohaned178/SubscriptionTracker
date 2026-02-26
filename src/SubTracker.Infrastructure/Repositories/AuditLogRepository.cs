using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(ApplicationDbContext context) : base(context) { }

    public async Task<(List<AuditLog> Items, int TotalCount)> GetUserLogsPaginatedAsync(string userId, int page, int pageSize)
    {
        var query = _dbSet
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.Timestamp);

        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
