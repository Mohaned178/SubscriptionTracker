using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Subscriptions;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class SubscriptionsController : BaseApiController
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _subscriptionService.GetUserSubscriptionsAsync(GetUserId(), page, pageSize);
        return Ok(ApiResponse<PaginatedResponse<SubscriptionResponseDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _subscriptionService.GetByIdAsync(id, GetUserId());
        if (result == null)
            return NotFound(ApiResponse<SubscriptionResponseDto>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<SubscriptionResponseDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubscriptionDto dto)
    {
        var result = await _subscriptionService.CreateAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<SubscriptionResponseDto>.SuccessResponse(result, "Subscription created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSubscriptionDto dto)
    {
        var result = await _subscriptionService.UpdateAsync(id, GetUserId(), dto);
        if (result == null)
            return NotFound(ApiResponse<SubscriptionResponseDto>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<SubscriptionResponseDto>.SuccessResponse(result, "Subscription updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _subscriptionService.DeleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Subscription deleted successfully"));
    }

    [HttpPatch("{id}/mark-paid")]
    public async Task<IActionResult> MarkAsPaid(int id, [FromBody] MarkAsPaidDto dto)
    {
        var result = await _subscriptionService.MarkAsPaidAsync(id, GetUserId(), dto);
        if (result == null)
            return NotFound(ApiResponse<SubscriptionResponseDto>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<SubscriptionResponseDto>.SuccessResponse(result, "Subscription marked as paid"));
    }

    [HttpPost("{id}/pause")]
    public async Task<IActionResult> Pause(int id)
    {
        var result = await _subscriptionService.PauseAsync(id, GetUserId());
        if (result == null)
            return NotFound(ApiResponse<SubscriptionResponseDto>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<SubscriptionResponseDto>.SuccessResponse(result, "Subscription paused"));
    }

    [HttpPost("{id}/resume")]
    public async Task<IActionResult> Resume(int id)
    {
        var result = await _subscriptionService.ResumeAsync(id, GetUserId());
        if (result == null)
            return NotFound(ApiResponse<SubscriptionResponseDto>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<SubscriptionResponseDto>.SuccessResponse(result, "Subscription resumed"));
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelSubscriptionDto dto)
    {
        var result = await _subscriptionService.CancelAsync(id, GetUserId(), dto);
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Subscription not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Subscription cancelled"));
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendarData([FromQuery] int year, [FromQuery] int month)
    {
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
            return BadRequest(ApiResponse<List<CalendarEventDto>>.FailResponse("Invalid year or month"));

        var result = await _subscriptionService.GetCalendarDataAsync(GetUserId(), year, month);
        return Ok(ApiResponse<List<CalendarEventDto>>.SuccessResponse(result));
    }

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _subscriptionService.GetOverdueAsync(GetUserId(), page, pageSize);
        return Ok(ApiResponse<PaginatedResponse<SubscriptionResponseDto>>.SuccessResponse(result));
    }
}
