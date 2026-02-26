using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class SubscriptionRepository : GenericRepository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<Subscription>> GetUserSubscriptionsWithCategoryAndTagsAsync(string userId)
    {
        return await _dbSet
            .Include(s => s.Category)
            .Include(s => s.SubscriptionTags).ThenInclude(st => st.Tag)
            .Where(s => s.UserId == userId)
            .ToListAsync();
    }

    public async Task<(List<Subscription> Items, int TotalCount)> GetUserSubscriptionsPaginatedAsync(string userId, int page, int pageSize)
    {
        var query = _dbSet
            .Include(s => s.Category)
            .Include(s => s.SubscriptionTags).ThenInclude(st => st.Tag)
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.NextBillingDate);

        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }

    public async Task<Subscription?> GetWithCategoryAsync(int id, string userId)
    {
        return await _dbSet
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
    }

    public async Task<Subscription?> GetWithCategoryAndTagsAsync(int id, string userId)
    {
        return await _dbSet
            .Include(s => s.Category)
            .Include(s => s.SubscriptionTags).ThenInclude(st => st.Tag)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
    }

    public async Task<Subscription?> GetByIdAndUserAsync(int id, string userId)
    {
        return await _dbSet.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
    }

    public async Task<Subscription?> FindDuplicateAsync(string userId, int excludeId, string name)
    {
        return await _dbSet
            .Where(s => s.UserId == userId && s.Id != excludeId
                && s.Name.ToLower() == name.ToLower()
                && s.Status != SubscriptionStatus.Cancelled)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Subscription>> GetOverdueSubscriptionsAsync(string userId)
    {
        return await _dbSet
            .Include(s => s.Category)
            .Include(s => s.SubscriptionTags).ThenInclude(st => st.Tag)
            .Where(s => s.UserId == userId && s.NextBillingDate < DateTime.UtcNow)
            .OrderBy(s => s.NextBillingDate)
            .ToListAsync();
    }

    public async Task<List<Subscription>> GetByUserAndCategoryAsync(string userId, int categoryId)
    {
        return await _dbSet
            .Where(s => s.UserId == userId && s.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task<List<Subscription>> GetUpcomingBillingAsync(DateTime threeDaysFromNow)
    {
        return await _dbSet
            .Include(s => s.User)
            .Where(s => s.NextBillingDate.Date <= threeDaysFromNow
                && s.Status != SubscriptionStatus.Paused
                && s.Status != SubscriptionStatus.Cancelled)
            .ToListAsync();
    }

    public async Task<List<Subscription>> GetExpiringTrialsAsync(DateTime today, DateTime tomorrow)
    {
        return await _dbSet
            .Where(s => s.IsTrial && s.TrialEndDate.HasValue
                && s.TrialEndDate.Value.Date >= today
                && s.TrialEndDate.Value.Date <= tomorrow)
            .ToListAsync();
    }

    public async Task<List<Subscription>> GetPaidPastDueAsync(DateTime today)
    {
        return await _dbSet
            .Where(s => s.NextBillingDate.Date < today
                && s.LastPaidDate.HasValue
                && s.LastPaidDate.Value.Date >= s.NextBillingDate.Date
                && s.Status != SubscriptionStatus.Paused
                && s.Status != SubscriptionStatus.Cancelled)
            .ToListAsync();
    }

    public async Task<List<Subscription>> GetAllWithUserAsync()
    {
        return await _dbSet.Include(s => s.User).ToListAsync();
    }

    public async Task<(List<Subscription> Items, int TotalCount)> GetAllPaginatedWithUserAndCategoryAsync(int page, int pageSize)
    {
        var query = _dbSet
            .Include(s => s.User)
            .Include(s => s.Category)
            .OrderByDescending(s => s.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }

    public async Task LoadCategoryAsync(Subscription subscription)
    {
        await _context.Entry(subscription).Reference(s => s.Category).LoadAsync();
    }
}
