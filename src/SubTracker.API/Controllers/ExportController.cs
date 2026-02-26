using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class ExportController : BaseApiController
{
    private readonly IExportService _exportService;

    public ExportController(IExportService exportService)
    {
        _exportService = exportService;
    }

    [HttpGet("subscriptions/csv")]
    public async Task<IActionResult> ExportSubscriptionsCsv()
    {
        var csvBytes = await _exportService.ExportSubscriptionsCsvAsync(GetUserId());
        return File(csvBytes, "text/csv", $"subscriptions_{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
