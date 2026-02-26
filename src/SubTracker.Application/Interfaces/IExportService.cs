namespace SubTracker.Application.Interfaces;

public interface IExportService
{
    Task<byte[]> ExportSubscriptionsCsvAsync(string userId);
}
