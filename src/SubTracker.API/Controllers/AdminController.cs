using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Admin;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Constants;

namespace SubTracker.API.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController : BaseApiController
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _adminService.GetAllUsersAsync();
        return Ok(ApiResponse<List<AdminUserDto>>.SuccessResponse(result));
    }

    [HttpGet("users/{id}")]
    public async Task<IActionResult> GetUserDetail(string id)
    {
        var result = await _adminService.GetUserDetailAsync(id);
        if (result == null)
            return NotFound(ApiResponse<AdminUserDetailDto>.FailResponse("User not found"));

        return Ok(ApiResponse<AdminUserDetailDto>.SuccessResponse(result));
    }

    [HttpPatch("users/{id}/toggle-active")]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var result = await _adminService.ToggleUserActiveAsync(id);
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("User not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "User status toggled successfully"));
    }

    [HttpPost("users/{id}/assign-role")]
    public async Task<IActionResult> AssignRole(string id, [FromBody] AssignRoleDto dto)
    {
        var result = await _adminService.AssignRoleAsync(id, dto.Role);
        if (!result)
            return BadRequest(ApiResponse<bool>.FailResponse("Invalid user or role"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, $"Role '{dto.Role}' assigned successfully"));
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await _adminService.GetStatisticsAsync();
        return Ok(ApiResponse<AdminStatisticsDto>.SuccessResponse(result));
    }

    [HttpGet("subscriptions/all")]
    public async Task<IActionResult> GetAllSubscriptions([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var result = await _adminService.GetAllSubscriptionsAsync(page, pageSize);
        return Ok(ApiResponse<PaginatedResponse<SubscriptionAdminDto>>.SuccessResponse(result));
    }
}
