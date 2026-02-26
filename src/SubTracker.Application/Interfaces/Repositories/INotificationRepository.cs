using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<(List<Notification> Items, int TotalCount)> GetUserNotificationsPaginatedAsync(string userId, int page, int pageSize);
    Task<int> GetUnreadCountAsync(string userId);
    Task<List<Notification>> GetUnreadByUserAsync(string userId);
}
