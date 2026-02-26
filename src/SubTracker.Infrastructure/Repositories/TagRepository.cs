using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class TagRepository : GenericRepository<Tag>, ITagRepository
{
    public TagRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<Tag>> GetUserTagsWithSubscriptionCountAsync(string userId)
    {
        return await _dbSet
            .Include(t => t.SubscriptionTags)
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<Tag?> GetWithSubscriptionTagsAsync(int id, string userId)
    {
        return await _dbSet
            .Include(t => t.SubscriptionTags)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }
}
