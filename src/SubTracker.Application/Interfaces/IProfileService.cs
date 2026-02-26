using Microsoft.AspNetCore.Http;
using SubTracker.Application.DTOs.Profile;

namespace SubTracker.Application.Interfaces;

public interface IProfileService
{
    Task<ProfileResponseDto?> GetProfileAsync(string userId);
    Task<ProfileResponseDto?> UpdateProfileAsync(string userId, UpdateProfileDto dto);
    Task<string?> UploadPictureAsync(string userId, Stream fileStream, string fileName);
}
