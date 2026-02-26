using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Enums;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Jobs;

public class BudgetJobs
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;
    private readonly ILogger<BudgetJobs> _logger;

    public BudgetJobs(
        ApplicationDbContext context,
        INotificationService notificationService,
        ILogger<BudgetJobs> logger)
    {
        _context = context;
        _notificationService = notificationService;
        _logger = logger;
    }


    public async Task CheckBudgetLimitsAsync()
    {
        _logger.LogInformation("Running budget limit check...");

        var budgets = await _context.Budgets
            .Include(b => b.Category)
            .Where(b => b.IsActive)
            .ToListAsync();

        foreach (var budget in budgets)
        {
            var subscriptions = await _context.Subscriptions
                .Where(s => s.UserId == budget.UserId && s.CategoryId == budget.CategoryId)
                .ToListAsync();

            var spending = subscriptions.Sum(s =>
                BillingDateCalculator.GetMonthlyEquivalent(s.Amount, s.BillingCycle));

            var percentage = budget.MonthlyLimit > 0
                ? (double)(spending / budget.MonthlyLimit) * 100
                : 0;

            string? message = null;

            if (percentage >= 100)
            {
                message = $"🚨 Budget exceeded! '{budget.Category.Name}' spending ({spending:C}) has exceeded the {budget.MonthlyLimit:C} limit.";
            }
            else if (percentage >= 95)
            {
                message = $"⚠️ Critical: '{budget.Category.Name}' spending ({spending:C}) is at {percentage:F0}% of the {budget.MonthlyLimit:C} limit.";
            }
            else if (percentage >= (double)budget.WarningThreshold)
            {
                message = $"💡 Warning: '{budget.Category.Name}' spending ({spending:C}) is at {percentage:F0}% of the {budget.MonthlyLimit:C} limit.";
            }

            if (message != null)
            {
                await _notificationService.CreateNotificationAsync(
                    budget.UserId, null, message, NotificationType.BudgetAlert);
            }
        }

        _logger.LogInformation("Budget limit check completed.");
    }
}
