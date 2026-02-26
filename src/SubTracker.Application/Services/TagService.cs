using SubTracker.Application.DTOs.Tags;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class TagService : ITagService
{
    private readonly IUnitOfWork _unitOfWork;

    public TagService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<TagResponseDto>> GetUserTagsAsync(string userId)
    {
        var tags = await _unitOfWork.Tags.GetUserTagsWithSubscriptionCountAsync(userId);
        return tags.Select(MapToDto).ToList();
    }

    public async Task<TagResponseDto> CreateAsync(string userId, CreateTagDto dto)
    {
        var exists = await _unitOfWork.Tags.AnyAsync(t => t.UserId == userId && t.Name == dto.Name);
        if (exists)
            throw new InvalidOperationException($"Tag '{dto.Name}' already exists.");

        var tag = new Tag
        {
            UserId = userId,
            Name = dto.Name,
            Color = dto.Color,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Tags.AddAsync(tag);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(tag);
    }

    public async Task<TagResponseDto?> UpdateAsync(int id, string userId, UpdateTagDto dto)
    {
        var tag = await _unitOfWork.Tags.GetWithSubscriptionTagsAsync(id, userId);
        if (tag == null) return null;

        if (dto.Name != null)
        {
            var nameExists = await _unitOfWork.Tags.AnyAsync(t => t.UserId == userId && t.Name == dto.Name && t.Id != id);
            if (nameExists)
                throw new InvalidOperationException($"Tag '{dto.Name}' already exists.");

            tag.Name = dto.Name;
        }

        if (dto.Color != null) tag.Color = dto.Color;

        await _unitOfWork.SaveChangesAsync();
        return MapToDto(tag);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var tag = await _unitOfWork.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (tag == null) return false;

        _unitOfWork.Tags.Remove(tag);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignToSubscriptionAsync(int subscriptionId, int tagId, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAndUserAsync(subscriptionId, userId);
        if (subscription == null) return false;

        var tag = await _unitOfWork.Tags.FirstOrDefaultAsync(t => t.Id == tagId && t.UserId == userId);
        if (tag == null) return false;

        var exists = await _unitOfWork.SubscriptionTags.AnyAsync(st => st.SubscriptionId == subscriptionId && st.TagId == tagId);
        if (exists) return true;

        await _unitOfWork.SubscriptionTags.AddAsync(new SubscriptionTag
        {
            SubscriptionId = subscriptionId,
            TagId = tagId
        });

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveFromSubscriptionAsync(int subscriptionId, int tagId, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAndUserAsync(subscriptionId, userId);
        if (subscription == null) return false;

        var link = await _unitOfWork.SubscriptionTags.GetLinkAsync(subscriptionId, tagId);
        if (link == null) return false;

        _unitOfWork.SubscriptionTags.Remove(link);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<List<TagResponseDto>> GetSubscriptionTagsAsync(int subscriptionId, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAndUserAsync(subscriptionId, userId);
        if (subscription == null) return new List<TagResponseDto>();

        var tags = await _unitOfWork.SubscriptionTags.GetTagsBySubscriptionAsync(subscriptionId);
        return tags.Select(MapToDto).ToList();
    }

    private static TagResponseDto MapToDto(Tag tag) => new()
    {
        Id = tag.Id,
        Name = tag.Name,
        Color = tag.Color,
        SubscriptionCount = tag.SubscriptionTags?.Count ?? 0,
        CreatedAt = tag.CreatedAt
    };
}
