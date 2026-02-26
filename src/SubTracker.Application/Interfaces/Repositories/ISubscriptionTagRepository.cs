using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface ISubscriptionTagRepository : IGenericRepository<SubscriptionTag>
{
    Task<List<Tag>> GetTagsBySubscriptionAsync(int subscriptionId);
    Task<SubscriptionTag?> GetLinkAsync(int subscriptionId, int tagId);
}
