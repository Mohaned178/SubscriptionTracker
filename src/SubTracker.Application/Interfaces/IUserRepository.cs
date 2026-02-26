using System.Security.Claims;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Interfaces;


public interface IUserRepository
{
    Task<ApplicationUser?> FindByIdAsync(string userId);
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<(bool Succeeded, List<string> Errors)> CreateAsync(ApplicationUser user, string password);
    Task<(bool Succeeded, List<string> Errors)> UpdateAsync(ApplicationUser user);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
    Task<bool> IsEmailConfirmedAsync(ApplicationUser user);
    Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user);
    Task<bool> ConfirmEmailAsync(ApplicationUser user, string token);
    Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user);
    Task<(bool Succeeded, List<string> Errors)> ResetPasswordAsync(ApplicationUser user, string token, string newPassword);
    Task<IList<string>> GetRolesAsync(ApplicationUser user);
    Task AddToRoleAsync(ApplicationUser user, string role);
    Task RemoveFromRolesAsync(ApplicationUser user, IEnumerable<string> roles);
    Task<IList<Claim>> GetClaimsAsync(ApplicationUser user);
    Task AddClaimAsync(ApplicationUser user, Claim claim);
    Task RemoveClaimAsync(ApplicationUser user, Claim claim);
    Task<List<ApplicationUser>> GetAllUsersAsync();
    Task<int> CountAsync();
    Task<int> CountAsync(Func<ApplicationUser, bool> predicate);
}
