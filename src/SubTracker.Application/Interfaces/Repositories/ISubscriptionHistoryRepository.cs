using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface ISubscriptionHistoryRepository : IGenericRepository<SubscriptionHistory>
{
    Task<List<SubscriptionHistory>> GetByUserAndDateRangeAsync(string userId, DateTime start, DateTime end);
    Task<decimal> GetCategorySpendingInMonthAsync(string userId, int categoryId, DateTime monthStart);
}
