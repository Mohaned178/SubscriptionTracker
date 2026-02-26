using System.Text;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Interfaces.Repositories;

namespace SubTracker.Application.Services;

public class ExportService : IExportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ExportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<byte[]> ExportSubscriptionsCsvAsync(string userId)
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetUserSubscriptionsWithCategoryAndTagsAsync(userId);
        var ordered = subscriptions.OrderBy(s => s.Name).ToList();

        var sb = new StringBuilder();
        sb.AppendLine("Name,Category,Amount,Currency,BillingCycle,Status,NextBillingDate,StartDate,IsTrial,TrialEndDate,Notes");

        foreach (var sub in ordered)
        {
            var status = BillingDateCalculator.CalculateStatus(sub.NextBillingDate, sub.LastPaidDate);
            sb.AppendLine(string.Join(",",
                EscapeCsv(sub.Name),
                EscapeCsv(sub.Category?.Name ?? ""),
                sub.Amount.ToString("F2"),
                sub.Currency,
                sub.BillingCycle.ToString(),
                status.ToString(),
                sub.NextBillingDate.ToString("yyyy-MM-dd"),
                sub.StartDate.ToString("yyyy-MM-dd"),
                sub.IsTrial.ToString(),
                sub.TrialEndDate?.ToString("yyyy-MM-dd") ?? "",
                EscapeCsv(sub.Notes ?? "")
            ));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
