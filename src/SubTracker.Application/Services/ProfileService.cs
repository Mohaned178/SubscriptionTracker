using AutoMapper;
using SubTracker.Application.DTOs.Profile;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;

    public ProfileService(
        IUnitOfWork unitOfWork,
        IUserRepository userRepository,
        IFileStorageService fileStorageService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
    }

    public async Task<ProfileResponseDto?> GetProfileAsync(string userId)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user == null) return null;

        var profile = await _unitOfWork.UserProfiles.GetByUserIdAsync(userId);
        var claims = await _userRepository.GetClaimsAsync(user);
        var fullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value ?? user.Email ?? "";

        var subscriptions = await _unitOfWork.Subscriptions.FindAsync(s => s.UserId == userId);

        var totalSubs = subscriptions.Count;
        var activeSubs = subscriptions.Count(s =>
            BillingDateCalculator.CalculateStatus(s.NextBillingDate, s.LastPaidDate) != SubscriptionStatus.Paid);
        var monthlySpending = subscriptions.Sum(s =>
            BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));

        return new ProfileResponseDto
        {
            UserId = userId,
            Email = user.Email ?? "",
            FullName = fullName,
            ProfilePicture = profile?.ProfilePicture,
            DateOfBirth = profile?.DateOfBirth,
            Country = profile?.Country,
            City = profile?.City,
            Address = profile?.Address,
            Phone = profile?.Phone,
            Bio = profile?.Bio,
            TotalSubscriptions = totalSubs,
            ActiveSubscriptions = activeSubs,
            MonthlySpending = monthlySpending,
            AccountCreatedAt = user.CreatedAt
        };
    }

    public async Task<ProfileResponseDto?> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user == null) return null;

        var profile = await _unitOfWork.UserProfiles.GetByUserIdAsync(userId);

        if (profile == null)
        {
            profile = new UserProfile { UserId = userId, CreatedAt = DateTime.UtcNow };
            await _unitOfWork.UserProfiles.AddAsync(profile);
        }

        _mapper.Map(dto, profile);
        profile.UpdatedAt = DateTime.UtcNow;

        if (dto.FullName != null)
        {
            var existingClaims = await _userRepository.GetClaimsAsync(user);
            var fullNameClaim = existingClaims.FirstOrDefault(c => c.Type == "FullName");
            if (fullNameClaim != null)
            {
                await _userRepository.RemoveClaimAsync(user, fullNameClaim);
            }
            await _userRepository.AddClaimAsync(user, new System.Security.Claims.Claim("FullName", dto.FullName));
        }

        await _unitOfWork.SaveChangesAsync();
        return await GetProfileAsync(userId);
    }

    public async Task<string?> UploadPictureAsync(string userId, Stream fileStream, string originalFileName)
    {
        if (fileStream.Length == 0) return null;

        var profile = await _unitOfWork.UserProfiles.GetByUserIdAsync(userId);
        if (profile == null)
        {
            profile = new UserProfile { UserId = userId, CreatedAt = DateTime.UtcNow };
            await _unitOfWork.UserProfiles.AddAsync(profile);
        }

        var fileName = $"{userId}_{Guid.NewGuid():N}{Path.GetExtension(originalFileName)}";

        profile.ProfilePicture = await _fileStorageService.SaveFileAsync(fileStream, fileName);
        profile.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        return profile.ProfilePicture;
    }
}
