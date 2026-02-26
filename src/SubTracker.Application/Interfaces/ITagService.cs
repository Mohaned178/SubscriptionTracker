using SubTracker.Application.DTOs.Tags;

namespace SubTracker.Application.Interfaces;

public interface ITagService
{
    Task<List<TagResponseDto>> GetUserTagsAsync(string userId);
    Task<TagResponseDto> CreateAsync(string userId, CreateTagDto dto);
    Task<TagResponseDto?> UpdateAsync(int id, string userId, UpdateTagDto dto);
    Task<bool> DeleteAsync(int id, string userId);
    Task<bool> AssignToSubscriptionAsync(int subscriptionId, int tagId, string userId);
    Task<bool> RemoveFromSubscriptionAsync(int subscriptionId, int tagId, string userId);
    Task<List<TagResponseDto>> GetSubscriptionTagsAsync(int subscriptionId, string userId);
}
