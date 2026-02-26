using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class NotificationPreferenceRepository : GenericRepository<NotificationPreference>, INotificationPreferenceRepository
{
    public NotificationPreferenceRepository(ApplicationDbContext context) : base(context) { }

    public async Task<NotificationPreference?> GetByUserIdAsync(string userId)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task<List<NotificationPreference>> GetAllWithUserAsync()
    {
        return await _dbSet.Include(p => p.User).ToListAsync();
    }

    public async Task<List<NotificationPreference>> GetDailyDigestEnabledAsync()
    {
        return await _dbSet
            .Include(p => p.User)
            .Where(p => p.DailySummaryEnabled && p.EmailEnabled)
            .ToListAsync();
    }
}
