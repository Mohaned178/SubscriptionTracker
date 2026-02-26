using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Profile;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class ProfileController : BaseApiController
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _profileService.GetProfileAsync(GetUserId());
        if (result == null)
            return NotFound(ApiResponse<ProfileResponseDto>.FailResponse("Profile not found"));

        return Ok(ApiResponse<ProfileResponseDto>.SuccessResponse(result));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var result = await _profileService.UpdateProfileAsync(GetUserId(), dto);
        if (result == null)
            return NotFound(ApiResponse<ProfileResponseDto>.FailResponse("User not found"));

        return Ok(ApiResponse<ProfileResponseDto>.SuccessResponse(result, "Profile updated successfully"));
    }

    [HttpPost("upload-picture")]
    public async Task<IActionResult> UploadPicture(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<string>.FailResponse("No file uploaded"));


        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return BadRequest(ApiResponse<string>.FailResponse("Invalid file type. Allowed: jpg, jpeg, png, gif, webp"));


        var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            return BadRequest(ApiResponse<string>.FailResponse("Invalid file content type"));

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(ApiResponse<string>.FailResponse("File size must be under 5MB"));

        using var stream = file.OpenReadStream();
        var result = await _profileService.UploadPictureAsync(GetUserId(), stream, file.FileName);
        if (result == null)
            return StatusCode(500, ApiResponse<string>.FailResponse("Failed to upload picture"));

        return Ok(ApiResponse<string>.SuccessResponse(result, "Profile picture uploaded successfully"));
    }
}
