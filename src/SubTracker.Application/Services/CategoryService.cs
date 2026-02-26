using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SubTracker.Application.DTOs.Categories;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private const string CategoriesCacheKey = "categories_all";

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache cache)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        if (_cache.TryGetValue(CategoriesCacheKey, out List<CategoryResponseDto>? cached) && cached != null)
            return cached;

        var categories = await _unitOfWork.Categories.GetAllAsync();
        var result = _mapper.Map<List<CategoryResponseDto>>(categories);

        _cache.Set(CategoriesCacheKey, result, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(30)
        });

        return result;
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        return category == null ? null : _mapper.Map<CategoryResponseDto>(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        category.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        _cache.Remove(CategoriesCacheKey);
        return _mapper.Map<CategoryResponseDto>(category);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return null;

        if (dto.Name != null) category.Name = dto.Name;
        if (dto.Icon != null) category.Icon = dto.Icon;
        if (dto.Color != null) category.Color = dto.Color;

        await _unitOfWork.SaveChangesAsync();
        _cache.Remove(CategoriesCacheKey);
        return _mapper.Map<CategoryResponseDto>(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetWithSubscriptionsAsync(id);
        if (category == null) return false;
        if (category.Subscriptions.Any())
        {
            throw new InvalidOperationException(
                $"Cannot delete category '{category.Name}' because it has {category.Subscriptions.Count} active subscription(s).");
        }

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync();
        _cache.Remove(CategoriesCacheKey);
        return true;
    }

    public async Task<CategoryUsageDto?> GetUsageAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetWithSubscriptionsAsync(id);
        if (category == null) return null;

        return new CategoryUsageDto
        {
            CategoryId = category.Id,
            CategoryName = category.Name,
            SubscriptionCount = category.Subscriptions.Count,
            TotalSpending = category.Subscriptions.Sum(s => s.Amount)
        };
    }
}
