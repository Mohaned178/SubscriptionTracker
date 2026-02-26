using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Budgets;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class BudgetsController : BaseApiController
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _budgetService.GetUserBudgetsAsync(GetUserId(), page, pageSize);
        return Ok(ApiResponse<PaginatedResponse<BudgetResponseDto>>.SuccessResponse(result));
    }

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview()
    {
        var result = await _budgetService.GetBudgetOverviewAsync(GetUserId());
        return Ok(ApiResponse<BudgetOverviewDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBudgetDto dto)
    {
        var result = await _budgetService.CreateAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetAll), null,
            ApiResponse<BudgetResponseDto>.SuccessResponse(result, "Budget created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBudgetDto dto)
    {
        var result = await _budgetService.UpdateAsync(id, GetUserId(), dto);
        if (result == null)
            return NotFound(ApiResponse<BudgetResponseDto>.FailResponse("Budget not found"));

        return Ok(ApiResponse<BudgetResponseDto>.SuccessResponse(result, "Budget updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _budgetService.DeleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Budget not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Budget deleted successfully"));
    }
}
