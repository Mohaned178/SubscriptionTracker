using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces.Repositories;

public interface IUserProfileRepository : IGenericRepository<UserProfile>
{
    Task<UserProfile?> GetByUserIdAsync(string userId);
}
