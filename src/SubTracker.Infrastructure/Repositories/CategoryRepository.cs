using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Category?> GetWithSubscriptionsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Subscriptions)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
