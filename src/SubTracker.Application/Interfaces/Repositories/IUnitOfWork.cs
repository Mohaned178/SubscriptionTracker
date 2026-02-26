namespace SubTracker.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    ISubscriptionRepository Subscriptions { get; }
    ICategoryRepository Categories { get; }
    ISubscriptionHistoryRepository SubscriptionHistories { get; }
    INotificationRepository Notifications { get; }
    INotificationPreferenceRepository NotificationPreferences { get; }
    IUserTaskRepository UserTasks { get; }
    ITaskReminderRepository TaskReminders { get; }
    IBudgetRepository Budgets { get; }
    ITagRepository Tags { get; }
    ISubscriptionTagRepository SubscriptionTags { get; }
    IAuditLogRepository AuditLogs { get; }
    IUserProfileRepository UserProfiles { get; }
    IPriceChangeHistoryRepository PriceChangeHistories { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
