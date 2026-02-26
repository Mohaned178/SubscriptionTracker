using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Notifications;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class NotificationsController : BaseApiController
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _notificationService.GetUserNotificationsAsync(GetUserId(), page, pageSize);
        var unreadCount = await _notificationService.GetUnreadCountAsync(GetUserId());

        return Ok(ApiResponse<object>.SuccessResponse(
            new { notifications = result, unreadCount }));
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var result = await _notificationService.MarkAsReadAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Notification not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Notification marked as read"));
    }

    [HttpPost("mark-all-read")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _notificationService.MarkAllAsReadAsync(GetUserId());
        return Ok(ApiResponse<bool>.SuccessResponse(true, "All notifications marked as read"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _notificationService.DeleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Notification not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Notification deleted"));
    }

    [HttpGet("preferences")]
    public async Task<IActionResult> GetPreferences()
    {
        var result = await _notificationService.GetPreferencesAsync(GetUserId());
        return Ok(ApiResponse<NotificationPreferenceDto>.SuccessResponse(result));
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences([FromBody] UpdateNotificationPreferenceDto dto)
    {
        var result = await _notificationService.UpdatePreferencesAsync(GetUserId(), dto);
        return Ok(ApiResponse<NotificationPreferenceDto>.SuccessResponse(result, "Preferences updated successfully"));
    }
}
