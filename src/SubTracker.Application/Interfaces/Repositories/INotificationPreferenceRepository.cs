using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface INotificationPreferenceRepository : IGenericRepository<NotificationPreference>
{
    Task<NotificationPreference?> GetByUserIdAsync(string userId);
    Task<List<NotificationPreference>> GetAllWithUserAsync();
    Task<List<NotificationPreference>> GetDailyDigestEnabledAsync();
}
