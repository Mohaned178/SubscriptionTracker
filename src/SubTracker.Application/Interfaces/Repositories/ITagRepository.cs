using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface ITagRepository : IGenericRepository<Tag>
{
    Task<List<Tag>> GetUserTagsWithSubscriptionCountAsync(string userId);
    Task<Tag?> GetWithSubscriptionTagsAsync(int id, string userId);
}
