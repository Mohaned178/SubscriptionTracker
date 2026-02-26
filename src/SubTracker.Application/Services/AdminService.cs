using AutoMapper;
using SubTracker.Application.DTOs.Admin;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Constants;
using SubTracker.Domain.Enums;

namespace SubTracker.Application.Services;

public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public AdminService(IUnitOfWork unitOfWork, IUserRepository userRepository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<List<AdminUserDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllUsersAsync();
        var result = new List<AdminUserDto>();

        foreach (var user in users)
        {
            var roles = await _userRepository.GetRolesAsync(user);
            var claims = await _userRepository.GetClaimsAsync(user);
            var fullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value ?? user.Email ?? "";

            var subscriptions = await _unitOfWork.Subscriptions.FindAsync(s => s.UserId == user.Id);

            result.Add(new AdminUserDto
            {
                UserId = user.Id,
                FullName = fullName,
                Email = user.Email ?? "",
                SubscriptionCount = subscriptions.Count,
                MonthlySpending = subscriptions.Sum(s =>
                    BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle)),
                IsActive = user.IsActive,
                Role = roles.FirstOrDefault() ?? Roles.User,
                CreatedAt = user.CreatedAt
            });
        }

        return result.OrderByDescending(u => u.CreatedAt).ToList();
    }

    public async Task<AdminUserDetailDto?> GetUserDetailAsync(string userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user == null) return null;

        var roles = await _userRepository.GetRolesAsync(user);
        var claims = await _userRepository.GetClaimsAsync(user);
        var fullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value ?? user.Email ?? "";

        var subscriptions = await _unitOfWork.Subscriptions.FindAsync(s => s.UserId == userId);

        foreach (var sub in subscriptions)
        {
            sub.Status = BillingDateCalculator.CalculateStatus(sub.NextBillingDate, sub.LastPaidDate);
        }

        return new AdminUserDetailDto
        {
            UserId = user.Id,
            FullName = fullName,
            Email = user.Email ?? "",
            SubscriptionCount = subscriptions.Count,
            ActiveSubscriptions = subscriptions.Count(s => s.Status == SubscriptionStatus.Active || s.Status == SubscriptionStatus.DueSoon || s.Status == SubscriptionStatus.DueToday),
            OverdueSubscriptions = subscriptions.Count(s => s.Status == SubscriptionStatus.Overdue),
            MonthlySpending = subscriptions.Sum(s =>
                BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle)),
            TotalSpending = subscriptions.Sum(s => s.Amount),
            IsActive = user.IsActive,
            Role = roles.FirstOrDefault() ?? Roles.User,
            CreatedAt = user.CreatedAt,
            SubscriptionNames = subscriptions.Select(s => s.Name).ToList()
        };
    }

    public async Task<bool> ToggleUserActiveAsync(string userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user == null) return false;

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);
        return true;
    }

    public async Task<bool> AssignRoleAsync(string userId, string role)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user == null) return false;

        if (role != Roles.Admin && role != Roles.User)
            return false;

        var existingRoles = await _userRepository.GetRolesAsync(user);
        await _userRepository.RemoveFromRolesAsync(user, existingRoles);
        await _userRepository.AddToRoleAsync(user, role);
        return true;
    }

    public async Task<AdminStatisticsDto> GetStatisticsAsync()
    {
        var totalUsers = await _userRepository.CountAsync();
        var activeUsers = await _userRepository.CountAsync(u => u.IsActive);
        var allSubscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var totalSubscriptions = allSubscriptions.Count;

        var totalMonthlyRevenue = allSubscriptions.Sum(s =>
            BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));

        var avgSubsPerUser = totalUsers > 0
            ? (double)totalSubscriptions / totalUsers
            : 0;

        var subscriptionsWithCategory = await _unitOfWork.Subscriptions.GetUserSubscriptionsWithCategoryAndTagsAsync("");

        var allSubsWithCat = await _unitOfWork.Subscriptions.GetAllWithUserAsync();


        var allSubsForStats = await _unitOfWork.Subscriptions.GetAllAsync();

        var popularCategories = allSubscriptions
            .GroupBy(s => s.CategoryId)
            .Select(g => new PopularCategoryDto
            {
                Name = g.Key.ToString(),
                Count = g.Count()
            })
            .OrderByDescending(c => c.Count)
            .Take(10)
            .ToList();

        var twelveMonthsAgo = DateTime.UtcNow.AddMonths(-12);
        var allUsers = await _userRepository.GetAllUsersAsync();
        var userGrowth = allUsers
            .Where(u => u.CreatedAt >= twelveMonthsAgo)
            .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new UserGrowthDto
            {
                Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                Count = g.Count()
            })
            .ToList();

        return new AdminStatisticsDto
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            TotalSubscriptions = totalSubscriptions,
            TotalMonthlyRevenue = Math.Round(totalMonthlyRevenue, 2),
            AverageSubscriptionsPerUser = Math.Round(avgSubsPerUser, 1),
            MostPopularCategories = popularCategories,
            UserGrowth = userGrowth
        };
    }

    public async Task<PaginatedResponse<SubscriptionAdminDto>> GetAllSubscriptionsAsync(int page, int pageSize)
    {
        var (subscriptions, totalCount) = await _unitOfWork.Subscriptions.GetAllPaginatedWithUserAndCategoryAsync(page, pageSize);
        var items = _mapper.Map<List<SubscriptionAdminDto>>(subscriptions);

        return new PaginatedResponse<SubscriptionAdminDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
