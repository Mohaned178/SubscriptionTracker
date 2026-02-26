using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Dashboard;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class DashboardController : BaseApiController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _dashboardService.GetSummaryAsync(GetUserId());
        return Ok(ApiResponse<DashboardSummaryDto>.SuccessResponse(result));
    }
}
