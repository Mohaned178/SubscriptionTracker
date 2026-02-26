using SubTracker.Application.Interfaces.Repositories;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    private ISubscriptionRepository? _subscriptions;
    private ICategoryRepository? _categories;
    private ISubscriptionHistoryRepository? _subscriptionHistories;
    private INotificationRepository? _notifications;
    private INotificationPreferenceRepository? _notificationPreferences;
    private IUserTaskRepository? _userTasks;
    private ITaskReminderRepository? _taskReminders;
    private IBudgetRepository? _budgets;
    private ITagRepository? _tags;
    private ISubscriptionTagRepository? _subscriptionTags;
    private IAuditLogRepository? _auditLogs;
    private IUserProfileRepository? _userProfiles;
    private IPriceChangeHistoryRepository? _priceChangeHistories;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public ISubscriptionRepository Subscriptions
        => _subscriptions ??= new SubscriptionRepository(_context);

    public ICategoryRepository Categories
        => _categories ??= new CategoryRepository(_context);

    public ISubscriptionHistoryRepository SubscriptionHistories
        => _subscriptionHistories ??= new SubscriptionHistoryRepository(_context);

    public INotificationRepository Notifications
        => _notifications ??= new NotificationRepository(_context);

    public INotificationPreferenceRepository NotificationPreferences
        => _notificationPreferences ??= new NotificationPreferenceRepository(_context);

    public IUserTaskRepository UserTasks
        => _userTasks ??= new UserTaskRepository(_context);

    public ITaskReminderRepository TaskReminders
        => _taskReminders ??= new TaskReminderRepository(_context);

    public IBudgetRepository Budgets
        => _budgets ??= new BudgetRepository(_context);

    public ITagRepository Tags
        => _tags ??= new TagRepository(_context);

    public ISubscriptionTagRepository SubscriptionTags
        => _subscriptionTags ??= new SubscriptionTagRepository(_context);

    public IAuditLogRepository AuditLogs
        => _auditLogs ??= new AuditLogRepository(_context);

    public IUserProfileRepository UserProfiles
        => _userProfiles ??= new UserProfileRepository(_context);

    public IPriceChangeHistoryRepository PriceChangeHistories
        => _priceChangeHistories ??= new PriceChangeHistoryRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
        => _context.Dispose();
}
