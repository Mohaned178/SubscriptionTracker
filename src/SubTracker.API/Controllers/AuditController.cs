using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Audit;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class AuditController : BaseApiController
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLog([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _auditService.GetUserAuditLogAsync(GetUserId(), page, pageSize);
        return Ok(ApiResponse<PaginatedResponse<AuditLogResponseDto>>.SuccessResponse(result));
    }
}
