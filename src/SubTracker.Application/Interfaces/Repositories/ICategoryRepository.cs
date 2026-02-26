using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<Category?> GetWithSubscriptionsAsync(int id);
}
