using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface ISubscriptionRepository : IGenericRepository<Subscription>
{
    Task<List<Subscription>> GetUserSubscriptionsWithCategoryAndTagsAsync(string userId);
    Task<(List<Subscription> Items, int TotalCount)> GetUserSubscriptionsPaginatedAsync(string userId, int page, int pageSize);
    Task<Subscription?> GetWithCategoryAsync(int id, string userId);
    Task<Subscription?> GetWithCategoryAndTagsAsync(int id, string userId);
    Task<Subscription?> GetByIdAndUserAsync(int id, string userId);
    Task<Subscription?> FindDuplicateAsync(string userId, int excludeId, string name);
    Task<List<Subscription>> GetOverdueSubscriptionsAsync(string userId);
    Task<List<Subscription>> GetByUserAndCategoryAsync(string userId, int categoryId);
    Task<List<Subscription>> GetUpcomingBillingAsync(DateTime threeDaysFromNow);
    Task<List<Subscription>> GetExpiringTrialsAsync(DateTime today, DateTime tomorrow);
    Task<List<Subscription>> GetPaidPastDueAsync(DateTime today);
    Task<List<Subscription>> GetAllWithUserAsync();
    Task<(List<Subscription> Items, int TotalCount)> GetAllPaginatedWithUserAndCategoryAsync(int page, int pageSize);
    Task LoadCategoryAsync(Subscription subscription);
}
