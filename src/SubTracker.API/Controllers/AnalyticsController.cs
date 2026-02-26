using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Analytics;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class AnalyticsController : BaseApiController
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("spending")]
    public async Task<IActionResult> GetSpending([FromQuery] int months = 12)
    {
        if (months < 1 || months > 24)
            return BadRequest(ApiResponse<SpendingAnalyticsDto>.FailResponse("Months must be between 1 and 24"));

        var result = await _analyticsService.GetSpendingAnalyticsAsync(GetUserId(), months);
        return Ok(ApiResponse<SpendingAnalyticsDto>.SuccessResponse(result));
    }

    [HttpGet("comparison")]
    public async Task<IActionResult> CompareMonths(
        [FromQuery] int year1, [FromQuery] int month1,
        [FromQuery] int year2, [FromQuery] int month2)
    {
        if (month1 < 1 || month1 > 12 || month2 < 1 || month2 > 12)
            return BadRequest(ApiResponse<MonthComparisonDto>.FailResponse("Invalid month value"));

        var result = await _analyticsService.CompareMonthsAsync(GetUserId(), year1, month1, year2, month2);
        return Ok(ApiResponse<MonthComparisonDto>.SuccessResponse(result));
    }

    [HttpGet("tasks")]
    public async Task<IActionResult> GetTaskAnalytics([FromQuery] int days = 30)
    {
        if (days < 1 || days > 365)
            return BadRequest(ApiResponse<TaskAnalyticsDto>.FailResponse("Days must be between 1 and 365"));

        var result = await _analyticsService.GetTaskAnalyticsAsync(GetUserId(), days);
        return Ok(ApiResponse<TaskAnalyticsDto>.SuccessResponse(result));
    }

    [HttpGet("trends")]
    public async Task<IActionResult> GetTrends([FromQuery] int months = 6)
    {
        if (months < 1 || months > 24)
            return BadRequest(ApiResponse<SpendingTrendsDto>.FailResponse("Months must be between 1 and 24"));

        var result = await _analyticsService.GetSpendingTrendsAsync(GetUserId(), months);
        return Ok(ApiResponse<SpendingTrendsDto>.SuccessResponse(result));
    }

    [HttpGet("savings")]
    public async Task<IActionResult> GetSavings()
    {
        var result = await _analyticsService.GetCancellationSavingsAsync(GetUserId());
        return Ok(ApiResponse<CancellationSavingsDto>.SuccessResponse(result));
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> GetForecast([FromQuery] int months = 6)
    {
        if (months < 1 || months > 24)
            return BadRequest(ApiResponse<SpendingForecastDto>.FailResponse("Months must be between 1 and 24"));

        var result = await _analyticsService.GetSpendingForecastAsync(GetUserId(), months);
        return Ok(ApiResponse<SpendingForecastDto>.SuccessResponse(result));
    }
}
