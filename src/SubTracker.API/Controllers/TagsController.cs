using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Tags;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[Authorize]
public class TagsController : BaseApiController
{
    private readonly ITagService _tagService;

    public TagsController(ITagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _tagService.GetUserTagsAsync(GetUserId());
        return Ok(ApiResponse<List<TagResponseDto>>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTagDto dto)
    {
        var result = await _tagService.CreateAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetAll), null,
            ApiResponse<TagResponseDto>.SuccessResponse(result, "Tag created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTagDto dto)
    {
        var result = await _tagService.UpdateAsync(id, GetUserId(), dto);
        if (result == null)
            return NotFound(ApiResponse<TagResponseDto>.FailResponse("Tag not found"));

        return Ok(ApiResponse<TagResponseDto>.SuccessResponse(result, "Tag updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tagService.DeleteAsync(id, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Tag not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Tag deleted successfully"));
    }

    [HttpPost("subscriptions/{subscriptionId}/assign")]
    public async Task<IActionResult> AssignToSubscription(int subscriptionId, [FromBody] AssignTagDto dto)
    {
        var result = await _tagService.AssignToSubscriptionAsync(subscriptionId, dto.TagId, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Subscription or tag not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Tag assigned successfully"));
    }

    [HttpDelete("subscriptions/{subscriptionId}/tags/{tagId}")]
    public async Task<IActionResult> RemoveFromSubscription(int subscriptionId, int tagId)
    {
        var result = await _tagService.RemoveFromSubscriptionAsync(subscriptionId, tagId, GetUserId());
        if (!result)
            return NotFound(ApiResponse<bool>.FailResponse("Subscription or tag assignment not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Tag removed successfully"));
    }

    [HttpGet("subscriptions/{subscriptionId}")]
    public async Task<IActionResult> GetSubscriptionTags(int subscriptionId)
    {
        var result = await _tagService.GetSubscriptionTagsAsync(subscriptionId, GetUserId());
        return Ok(ApiResponse<List<TagResponseDto>>.SuccessResponse(result));
    }
}
