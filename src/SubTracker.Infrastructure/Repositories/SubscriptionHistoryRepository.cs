using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class SubscriptionHistoryRepository : GenericRepository<SubscriptionHistory>, ISubscriptionHistoryRepository
{
    public SubscriptionHistoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<SubscriptionHistory>> GetByUserAndDateRangeAsync(string userId, DateTime start, DateTime end)
    {
        return await _dbSet
            .Include(h => h.Subscription)
            .ThenInclude(s => s.Category)
            .Where(h => h.Subscription.UserId == userId && h.PaidDate >= start && h.PaidDate <= end)
            .ToListAsync();
    }

    public async Task<decimal> GetCategorySpendingInMonthAsync(string userId, int categoryId, DateTime monthStart)
    {
        return await _dbSet
            .Where(h => h.PaidDate >= monthStart
                && h.Subscription.UserId == userId
                && h.Subscription.CategoryId == categoryId)
            .SumAsync(h => h.Amount);
    }
}
