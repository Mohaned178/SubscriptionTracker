using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Categories;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Constants;

namespace SubTracker.API.Controllers;

[Authorize]
public class CategoriesController : BaseApiController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllAsync();
        return Ok(ApiResponse<List<CategoryResponseDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _categoryService.GetByIdAsync(id);
        if (result == null)
            return NotFound(ApiResponse<CategoryResponseDto>.FailResponse("Category not found"));

        return Ok(ApiResponse<CategoryResponseDto>.SuccessResponse(result));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var result = await _categoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<CategoryResponseDto>.SuccessResponse(result, "Category created successfully"));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        var result = await _categoryService.UpdateAsync(id, dto);
        if (result == null)
            return NotFound(ApiResponse<CategoryResponseDto>.FailResponse("Category not found"));

        return Ok(ApiResponse<CategoryResponseDto>.SuccessResponse(result, "Category updated successfully"));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Category not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Category deleted successfully"));
    }

    [HttpGet("{id}/usage")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetUsage(int id)
    {
        var result = await _categoryService.GetUsageAsync(id);
        if (result == null)
            return NotFound(ApiResponse<CategoryUsageDto>.FailResponse("Category not found"));

        return Ok(ApiResponse<CategoryUsageDto>.SuccessResponse(result));
    }
}
