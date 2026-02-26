using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces;


public interface ITokenService
{
    string GenerateToken(ApplicationUser user, IList<string> roles, string fullName);
}
