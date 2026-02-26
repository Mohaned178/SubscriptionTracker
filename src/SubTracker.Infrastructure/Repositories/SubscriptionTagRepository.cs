using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class SubscriptionTagRepository : GenericRepository<SubscriptionTag>, ISubscriptionTagRepository
{
    public SubscriptionTagRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<Tag>> GetTagsBySubscriptionAsync(int subscriptionId)
    {
        return await _dbSet
            .Include(st => st.Tag)
            .ThenInclude(t => t.SubscriptionTags)
            .Where(st => st.SubscriptionId == subscriptionId)
            .Select(st => st.Tag)
            .ToListAsync();
    }

    public async Task<SubscriptionTag?> GetLinkAsync(int subscriptionId, int tagId)
    {
        return await _dbSet.FirstOrDefaultAsync(st => st.SubscriptionId == subscriptionId && st.TagId == tagId);
    }
}
