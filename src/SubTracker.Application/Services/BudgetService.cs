using SubTracker.Application.DTOs.Budgets;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IUnitOfWork _unitOfWork;

    public BudgetService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResponse<BudgetResponseDto>> GetUserBudgetsAsync(string userId, int page = 1, int pageSize = 20)
    {
        var budgets = await _unitOfWork.Budgets.GetUserBudgetsWithCategoryAsync(userId);

        var result = new List<BudgetResponseDto>();
        foreach (var budget in budgets)
        {
            var spending = await CalculateCategorySpending(userId, budget.CategoryId);
            result.Add(MapToBudgetResponse(budget, spending));
        }

        var paged = result.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PaginatedResponse<BudgetResponseDto>
        {
            Items = paged,
            Page = page,
            PageSize = pageSize,
            TotalCount = result.Count
        };
    }

    public async Task<BudgetOverviewDto> GetBudgetOverviewAsync(string userId)
    {
        var paginatedBudgets = await GetUserBudgetsAsync(userId, 1, int.MaxValue);
        var budgets = paginatedBudgets.Items;
        var activeBudgets = budgets.Where(b => b.IsActive).ToList();

        return new BudgetOverviewDto
        {
            TotalBudget = activeBudgets.Sum(b => b.MonthlyLimit),
            TotalSpending = activeBudgets.Sum(b => b.CurrentSpending),
            TotalRemaining = activeBudgets.Sum(b => b.RemainingBudget),
            OverallPercentage = activeBudgets.Sum(b => b.MonthlyLimit) > 0
                ? (double)Math.Round(activeBudgets.Sum(b => b.CurrentSpending) / activeBudgets.Sum(b => b.MonthlyLimit) * 100, 1)
                : 0,
            Budgets = budgets
        };
    }

    public async Task<BudgetResponseDto> CreateAsync(string userId, CreateBudgetDto dto)
    {
        var existing = await _unitOfWork.Budgets.GetActiveByUserAndCategoryAsync(userId, dto.CategoryId);
        if (existing != null)
            throw new InvalidOperationException("A budget already exists for this category");

        var budget = new Budget
        {
            UserId = userId,
            CategoryId = dto.CategoryId,
            MonthlyLimit = dto.MonthlyLimit,
            WarningThreshold = dto.WarningThreshold,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Budgets.AddAsync(budget);
        await _unitOfWork.SaveChangesAsync();

        await _unitOfWork.Budgets.LoadCategoryAsync(budget);
        var spending = await CalculateCategorySpending(userId, budget.CategoryId);
        return MapToBudgetResponse(budget, spending);
    }

    public async Task<BudgetResponseDto?> UpdateAsync(int id, string userId, UpdateBudgetDto dto)
    {
        var budget = await _unitOfWork.Budgets.GetByIdAndUserWithCategoryAsync(id, userId);
        if (budget == null) return null;

        if (dto.MonthlyLimit.HasValue) budget.MonthlyLimit = dto.MonthlyLimit.Value;
        if (dto.WarningThreshold.HasValue) budget.WarningThreshold = dto.WarningThreshold.Value;
        if (dto.IsActive.HasValue) budget.IsActive = dto.IsActive.Value;

        budget.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        var spending = await CalculateCategorySpending(userId, budget.CategoryId);
        return MapToBudgetResponse(budget, spending);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var budget = await _unitOfWork.Budgets.GetByIdAndUserAsync(id, userId);
        if (budget == null) return false;

        _unitOfWork.Budgets.Remove(budget);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private async Task<decimal> CalculateCategorySpending(string userId, int categoryId)
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetByUserAndCategoryAsync(userId, categoryId);
        return subscriptions.Sum(s => BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));
    }

    private static BudgetResponseDto MapToBudgetResponse(Budget budget, decimal spending)
    {
        var percentUsed = budget.MonthlyLimit > 0
            ? Math.Round((double)(spending / budget.MonthlyLimit) * 100, 1)
            : 0;

        var status = percentUsed >= 100 ? "Exceeded"
            : percentUsed >= 95 ? "Critical"
            : percentUsed >= (double)budget.WarningThreshold ? "Warning"
            : "OnTrack";

        return new BudgetResponseDto
        {
            Id = budget.Id,
            CategoryId = budget.CategoryId,
            CategoryName = budget.Category?.Name ?? "",
            CategoryColor = budget.Category?.Color,
            CategoryIcon = budget.Category?.Icon,
            MonthlyLimit = budget.MonthlyLimit,
            CurrentSpending = Math.Round(spending, 2),
            RemainingBudget = Math.Round(budget.MonthlyLimit - spending, 2),
            PercentageUsed = percentUsed,
            WarningThreshold = budget.WarningThreshold,
            IsActive = budget.IsActive,
            Status = status
        };
    }
}
