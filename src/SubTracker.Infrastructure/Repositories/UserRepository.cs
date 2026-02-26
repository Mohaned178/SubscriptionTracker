using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Models;

namespace SubTracker.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ApplicationUser?> FindByIdAsync(string userId)
        => await _userManager.FindByIdAsync(userId);

    public async Task<ApplicationUser?> FindByEmailAsync(string email)
        => await _userManager.FindByEmailAsync(email);

    public async Task<(bool Succeeded, List<string> Errors)> CreateAsync(ApplicationUser user, string password)
    {
        var result = await _userManager.CreateAsync(user, password);
        return (result.Succeeded, result.Errors.Select(e => e.Description).ToList());
    }

    public async Task<(bool Succeeded, List<string> Errors)> UpdateAsync(ApplicationUser user)
    {
        var result = await _userManager.UpdateAsync(user);
        return (result.Succeeded, result.Errors.Select(e => e.Description).ToList());
    }

    public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        => await _userManager.CheckPasswordAsync(user, password);

    public async Task<bool> IsEmailConfirmedAsync(ApplicationUser user)
        => await _userManager.IsEmailConfirmedAsync(user);

    public async Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user)
        => await _userManager.GenerateEmailConfirmationTokenAsync(user);

    public async Task<bool> ConfirmEmailAsync(ApplicationUser user, string token)
    {
        var result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }

    public async Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user)
        => await _userManager.GeneratePasswordResetTokenAsync(user);

    public async Task<(bool Succeeded, List<string> Errors)> ResetPasswordAsync(ApplicationUser user, string token, string newPassword)
    {
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        return (result.Succeeded, result.Errors.Select(e => e.Description).ToList());
    }

    public async Task<IList<string>> GetRolesAsync(ApplicationUser user)
        => await _userManager.GetRolesAsync(user);

    public async Task AddToRoleAsync(ApplicationUser user, string role)
        => await _userManager.AddToRoleAsync(user, role);

    public async Task RemoveFromRolesAsync(ApplicationUser user, IEnumerable<string> roles)
        => await _userManager.RemoveFromRolesAsync(user, roles);

    public async Task<IList<Claim>> GetClaimsAsync(ApplicationUser user)
        => await _userManager.GetClaimsAsync(user);

    public async Task AddClaimAsync(ApplicationUser user, Claim claim)
        => await _userManager.AddClaimAsync(user, claim);

    public async Task RemoveClaimAsync(ApplicationUser user, Claim claim)
        => await _userManager.RemoveClaimAsync(user, claim);

    public async Task<List<ApplicationUser>> GetAllUsersAsync()
        => await _userManager.Users.ToListAsync();

    public async Task<int> CountAsync()
        => await _userManager.Users.CountAsync();

    public async Task<int> CountAsync(Func<ApplicationUser, bool> predicate)
        => await Task.FromResult(_userManager.Users.Count(predicate));
}
