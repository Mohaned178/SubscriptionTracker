using AutoMapper;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.DTOs.Subscriptions;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;

    public SubscriptionService(IUnitOfWork unitOfWork, IMapper mapper, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _auditService = auditService;
    }

    public async Task<PaginatedResponse<SubscriptionResponseDto>> GetUserSubscriptionsAsync(string userId, int page, int pageSize)
    {
        var (subscriptions, totalCount) = await _unitOfWork.Subscriptions.GetUserSubscriptionsPaginatedAsync(userId, page, pageSize);

        foreach (var sub in subscriptions)
        {
            sub.Status = BillingDateCalculator.CalculateStatus(sub.NextBillingDate, sub.LastPaidDate);
        }

        return new PaginatedResponse<SubscriptionResponseDto>
        {
            Items = _mapper.Map<List<SubscriptionResponseDto>>(subscriptions),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<SubscriptionResponseDto?> GetByIdAsync(int id, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetWithCategoryAndTagsAsync(id, userId);
        if (subscription == null) return null;

        subscription.Status = BillingDateCalculator.CalculateStatus(subscription.NextBillingDate, subscription.LastPaidDate);
        return _mapper.Map<SubscriptionResponseDto>(subscription);
    }

    public async Task<SubscriptionResponseDto> CreateAsync(string userId, CreateSubscriptionDto dto)
    {
        var subscription = _mapper.Map<Subscription>(dto);
        subscription.UserId = userId;
        subscription.StartDate = dto.StartDate ?? DateTime.UtcNow;
        subscription.NextBillingDate = subscription.StartDate;
        subscription.Status = SubscriptionStatus.Active;
        subscription.CreatedAt = DateTime.UtcNow;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Subscriptions.AddAsync(subscription);
        await _unitOfWork.SaveChangesAsync();

        await _unitOfWork.Subscriptions.LoadCategoryAsync(subscription);

        var response = _mapper.Map<SubscriptionResponseDto>(subscription);

        var duplicate = await _unitOfWork.Subscriptions.FindDuplicateAsync(userId, subscription.Id, dto.Name);
        if (duplicate != null)
            response.DuplicateWarning = $"You already have a subscription named '{duplicate.Name}' (ID: {duplicate.Id}).";

        await _auditService.LogAsync(userId, "Subscription", subscription.Id, "Created", $"Name: {dto.Name}, Amount: {dto.Amount} {dto.Currency}");

        return response;
    }

    public async Task<SubscriptionResponseDto?> UpdateAsync(int id, string userId, UpdateSubscriptionDto dto)
    {
        var subscription = await _unitOfWork.Subscriptions.GetWithCategoryAsync(id, userId);
        if (subscription == null) return null;

        bool categoryChanged = false;

        if (dto.Name != null) subscription.Name = dto.Name;
        if (dto.CategoryId.HasValue && subscription.CategoryId != dto.CategoryId.Value)
        {
            subscription.CategoryId = dto.CategoryId.Value;
            categoryChanged = true;
        }
        if (dto.Amount.HasValue && dto.Amount.Value != subscription.Amount)
        {
            await _unitOfWork.PriceChangeHistories.AddAsync(new PriceChangeHistory
            {
                SubscriptionId = subscription.Id,
                OldAmount = subscription.Amount,
                NewAmount = dto.Amount.Value,
                OldCurrency = subscription.Currency,
                NewCurrency = dto.Currency ?? subscription.Currency,
                ChangedAt = DateTime.UtcNow
            });
            subscription.Amount = dto.Amount.Value;
        }
        if (dto.Currency != null) subscription.Currency = dto.Currency;
        if (dto.Notes != null) subscription.Notes = dto.Notes;
        if (dto.CompanyInfo != null) subscription.CompanyInfo = dto.CompanyInfo;
        if (dto.IsTrial.HasValue) subscription.IsTrial = dto.IsTrial.Value;
        if (dto.TrialEndDate.HasValue) subscription.TrialEndDate = dto.TrialEndDate.Value;

        if (dto.StartDate.HasValue)
        {
            subscription.StartDate = dto.StartDate.Value;
            if (subscription.LastPaidDate == null)
            {
                subscription.NextBillingDate = subscription.StartDate;
            }
        }

        if (dto.BillingCycle.HasValue)
        {
            subscription.BillingCycle = dto.BillingCycle.Value;
            if (!dto.StartDate.HasValue)
            {
                var baseDate = subscription.LastPaidDate ?? subscription.StartDate;
                subscription.NextBillingDate = BillingDateCalculator.CalculateNextBillingDate(baseDate, dto.BillingCycle.Value);
            }
        }

        subscription.UpdatedAt = DateTime.UtcNow;
        subscription.Status = BillingDateCalculator.CalculateStatus(subscription.NextBillingDate, subscription.LastPaidDate);

        await _unitOfWork.SaveChangesAsync();

        if (categoryChanged)
        {
            await _unitOfWork.Subscriptions.LoadCategoryAsync(subscription);
        }

        await _auditService.LogAsync(userId, "Subscription", id, "Updated");

        return _mapper.Map<SubscriptionResponseDto>(subscription);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAndUserAsync(id, userId);
        if (subscription == null) return false;

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = DateTime.UtcNow;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        await _auditService.LogAsync(userId, "Subscription", id, "Deleted (soft)", subscription.Name);
        return true;
    }

    public async Task<SubscriptionResponseDto?> MarkAsPaidAsync(int id, string userId, MarkAsPaidDto dto)
    {
        var subscription = await _unitOfWork.Subscriptions.GetWithCategoryAsync(id, userId);
        if (subscription == null) return null;

        var history = new SubscriptionHistory
        {
            SubscriptionId = subscription.Id,
            PaidDate = DateTime.UtcNow,
            Amount = subscription.Amount,
            BillingCycle = subscription.BillingCycle.ToString(),
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.SubscriptionHistories.AddAsync(history);

        subscription.LastPaidDate = DateTime.UtcNow;
        subscription.NextBillingDate = BillingDateCalculator.CalculateNextBillingDate(
            DateTime.UtcNow, subscription.BillingCycle);
        subscription.Status = SubscriptionStatus.Active;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(userId, "Subscription", id, "Payment", $"Amount: {subscription.Amount} {subscription.Currency}");

        var response = _mapper.Map<SubscriptionResponseDto>(subscription);

        var budget = await _unitOfWork.Budgets.GetActiveByUserAndCategoryAsync(userId, subscription.CategoryId);
        if (budget != null)
        {
            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var categorySpending = await _unitOfWork.SubscriptionHistories.GetCategorySpendingInMonthAsync(userId, subscription.CategoryId, monthStart);

            var percentage = budget.MonthlyLimit > 0
                ? (double)(categorySpending / budget.MonthlyLimit * 100)
                : 0;

            if (categorySpending > budget.MonthlyLimit)
                response.BudgetWarning = $"⚠️ Over budget! {subscription.Category.Name} spending ({categorySpending:C}) exceeds limit ({budget.MonthlyLimit:C}) by {categorySpending - budget.MonthlyLimit:C}.";
            else if (percentage >= 80)
                response.BudgetWarning = $"⚡ {subscription.Category.Name} budget is {percentage:F0}% used ({categorySpending:C} of {budget.MonthlyLimit:C}).";
        }

        return response;
    }

    public async Task<SubscriptionResponseDto?> PauseAsync(int id, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetWithCategoryAndTagsAsync(id, userId);
        if (subscription == null) return null;
        if (subscription.Status == SubscriptionStatus.Cancelled)
            throw new InvalidOperationException("Cannot pause a cancelled subscription.");

        subscription.Status = SubscriptionStatus.Paused;
        subscription.PausedAt = DateTime.UtcNow;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        await _auditService.LogAsync(userId, "Subscription", id, "Paused");
        return _mapper.Map<SubscriptionResponseDto>(subscription);
    }

    public async Task<SubscriptionResponseDto?> ResumeAsync(int id, string userId)
    {
        var subscription = await _unitOfWork.Subscriptions.GetWithCategoryAndTagsAsync(id, userId);
        if (subscription == null) return null;
        if (subscription.Status != SubscriptionStatus.Paused)
            throw new InvalidOperationException("Only paused subscriptions can be resumed.");

        subscription.NextBillingDate = BillingDateCalculator.CalculateNextBillingDate(
            DateTime.UtcNow, subscription.BillingCycle);
        subscription.Status = SubscriptionStatus.Active;
        subscription.PausedAt = null;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        await _auditService.LogAsync(userId, "Subscription", id, "Resumed");
        return _mapper.Map<SubscriptionResponseDto>(subscription);
    }

    public async Task<bool> CancelAsync(int id, string userId, CancelSubscriptionDto dto)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAndUserAsync(id, userId);
        if (subscription == null) return false;

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = DateTime.UtcNow;
        subscription.CancellationReason = dto.Reason;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        await _auditService.LogAsync(userId, "Subscription", id, "Cancelled", dto.Reason);
        return true;
    }

    public async Task<List<CalendarEventDto>> GetCalendarDataAsync(string userId, int year, int month)
    {
        var startOfMonth = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
        var rangeStart = startOfMonth.AddDays(-7);
        var rangeEnd = endOfMonth.AddDays(7);

        var events = new List<CalendarEventDto>();

        var history = await _unitOfWork.SubscriptionHistories.GetByUserAndDateRangeAsync(userId, rangeStart, rangeEnd);

        var paidDates = history
            .GroupBy(h => h.SubscriptionId)
            .ToDictionary(g => g.Key, g => new HashSet<DateTime>(g.Select(x => x.PaidDate.Date)));

        foreach (var record in history)
        {
            events.Add(new CalendarEventDto
            {
                Id = record.SubscriptionId,
                Title = record.Subscription.Name,
                Start = record.PaidDate,
                BackgroundColor = "rgba(16, 185, 129, 0.2)",
                BorderColor = "#10b981",
                Status = "Paid",
                Amount = record.Amount,
                Currency = record.Subscription.Currency,
                CategoryIcon = record.Subscription.Category?.Icon
            });
        }

        var subscriptions = await _unitOfWork.Subscriptions.GetUserSubscriptionsWithCategoryAndTagsAsync(userId);

        foreach (var sub in subscriptions)
        {
            var subPaidDates = paidDates.TryGetValue(sub.Id, out var dates) ? dates : new HashSet<DateTime>();

            var currentDate = sub.NextBillingDate.Date;
            int safetyCounter = 0;

            while (currentDate <= rangeEnd.Date && safetyCounter < 500)
            {
                if (currentDate >= rangeStart.Date && !subPaidDates.Contains(currentDate))
                {
                    var projectedStatus = BillingDateCalculator.CalculateStatus(currentDate, sub.LastPaidDate);

                    string bgColor = "rgba(59, 130, 246, 0.2)";
                    string borderColor = "#3b82f6";

                    if (projectedStatus == SubscriptionStatus.Overdue)
                    {
                        bgColor = "rgba(239, 68, 68, 0.2)";
                        borderColor = "#ef4444";
                    }
                    else if (projectedStatus == SubscriptionStatus.DueSoon || projectedStatus == SubscriptionStatus.DueToday)
                    {
                        bgColor = "rgba(245, 158, 11, 0.2)";
                        borderColor = "#f59e0b";
                    }

                    events.Add(new CalendarEventDto
                    {
                        Id = sub.Id,
                        Title = sub.Name,
                        Start = currentDate,
                        BackgroundColor = bgColor,
                        BorderColor = borderColor,
                        Status = projectedStatus.ToString(),
                        Amount = sub.Amount,
                        Currency = sub.Currency,
                        CategoryIcon = sub.Category?.Icon
                    });
                }

                var nextDate = BillingDateCalculator.CalculateNextBillingDate(currentDate, sub.BillingCycle);
                if (nextDate <= currentDate) break;
                currentDate = nextDate;
                safetyCounter++;
            }

            if (sub.StartDate.Date >= rangeStart.Date && sub.StartDate.Date <= rangeEnd.Date && sub.StartDate.Date < sub.NextBillingDate.Date)
            {
                events.Add(new CalendarEventDto
                {
                    Id = sub.Id,
                    Title = sub.Name,
                    Start = sub.StartDate,
                    BackgroundColor = "#1976D2",
                    BorderColor = "#1976D2",
                    Status = "Start Date",
                    Amount = sub.Amount,
                    Currency = sub.Currency,
                    CategoryIcon = sub.Category?.Icon
                });
            }
        }

        return events.OrderBy(e => e.Start).ToList();
    }

    public async Task<PaginatedResponse<SubscriptionResponseDto>> GetOverdueAsync(string userId, int page, int pageSize)
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetOverdueSubscriptionsAsync(userId);

        var overdue = subscriptions
            .Where(s =>
            {
                s.Status = BillingDateCalculator.CalculateStatus(s.NextBillingDate, s.LastPaidDate);
                return s.Status == SubscriptionStatus.Overdue;
            })
            .ToList();

        var paged = overdue
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PaginatedResponse<SubscriptionResponseDto>
        {
            Items = _mapper.Map<List<SubscriptionResponseDto>>(paged),
            Page = page,
            PageSize = pageSize,
            TotalCount = overdue.Count
        };
    }
}
