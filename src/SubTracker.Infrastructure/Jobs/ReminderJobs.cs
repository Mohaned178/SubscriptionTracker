using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SubTracker.Application.Helpers;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Enums;
using SubTracker.Infrastructure.Data;

namespace SubTracker.Infrastructure.Jobs;

public class ReminderJobs
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;
    private readonly IEmailService _emailService;
    private readonly ILogger<ReminderJobs> _logger;

    public ReminderJobs(
        ApplicationDbContext context,
        INotificationService notificationService,
        IEmailService emailService,
        ILogger<ReminderJobs> logger)
    {
        _context = context;
        _notificationService = notificationService;
        _emailService = emailService;
        _logger = logger;
    }


    public async Task SendSubscriptionRemindersAsync()
    {
        _logger.LogInformation("Running subscription reminder job...");

        var preferences = await _context.NotificationPreferences
            .Include(p => p.User)
            .ToListAsync();

        foreach (var pref in preferences)
        {
            if (!pref.InAppEnabled && !pref.EmailEnabled)
                continue;

            var reminderDate = DateTime.UtcNow.Date.AddDays(pref.SubscriptionReminderDays);
            var today = DateTime.UtcNow.Date;

            var upcomingSubs = await _context.Subscriptions
                .Where(s => s.UserId == pref.UserId
                    && s.NextBillingDate.Date >= today
                    && s.NextBillingDate.Date <= reminderDate)
                .ToListAsync();

            foreach (var sub in upcomingSubs)
            {
                var daysUntil = (sub.NextBillingDate.Date - today).Days;
                var message = $"🔔 '{sub.Name}' renewal of {sub.Amount} {sub.Currency} is in {daysUntil} day(s).";

                if (pref.InAppEnabled)
                {
                    await _notificationService.CreateNotificationAsync(
                        pref.UserId, sub.Id, message, NotificationType.DueSoon);
                }

                if (pref.EmailEnabled && pref.User.Email != null)
                {
                    try
                    {
                        await _emailService.SendEmailAsync(pref.User.Email,
                            $"Subscription Reminder: {sub.Name}",
                            $"<p>{message}</p>");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to send reminder email to {Email}", pref.User.Email);
                    }
                }
            }
        }

        _logger.LogInformation("Subscription reminder job completed.");
    }


    public async Task ProcessTaskRemindersAsync()
    {
        var now = DateTime.UtcNow;
        var window = now.AddMinutes(15);

        var pendingReminders = await _context.TaskReminders
            .Include(r => r.Task)
            .ThenInclude(t => t.User)
            .Where(r => !r.IsSent && r.ReminderTime >= now && r.ReminderTime <= window)
            .ToListAsync();

        foreach (var reminder in pendingReminders)
        {
            var task = reminder.Task;
            var message = $"⏰ Task '{task.Title}' is due on {task.DueDate:MMM dd, yyyy}.";


            var pref = await _context.NotificationPreferences
                .FirstOrDefaultAsync(p => p.UserId == task.UserId);

            var sendInApp = pref?.InAppEnabled ?? true;
            var sendEmail = pref?.EmailEnabled ?? false;

            if (sendInApp)
            {
                await _notificationService.CreateNotificationAsync(
                    task.UserId, null, message, NotificationType.TaskReminder);
            }

            if (sendEmail && reminder.Channel != ReminderChannel.InApp && task.User.Email != null)
            {
                try
                {
                    await _emailService.SendEmailAsync(task.User.Email,
                        $"Task Reminder: {task.Title}",
                        $"<p>{message}</p>");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send task reminder email");
                }
            }

            reminder.IsSent = true;
        }

        await _context.SaveChangesAsync();
    }


    public async Task SendDailyDigestAsync()
    {
        _logger.LogInformation("Running daily digest job...");

        var preferences = await _context.NotificationPreferences
            .Include(p => p.User)
            .Where(p => p.DailySummaryEnabled && p.EmailEnabled)
            .ToListAsync();

        var today = DateTime.UtcNow.Date;

        foreach (var pref in preferences)
        {
            if (pref.User.Email == null) continue;

            var todayTasks = await _context.UserTasks
                .Where(t => t.UserId == pref.UserId && t.DueDate.Date == today && !t.IsCompleted)
                .ToListAsync();

            var upcomingSubs = await _context.Subscriptions
                .Where(s => s.UserId == pref.UserId
                    && s.NextBillingDate.Date >= today
                    && s.NextBillingDate.Date <= today.AddDays(3))
                .ToListAsync();

            if (!todayTasks.Any() && !upcomingSubs.Any())
                continue;

            var taskList = todayTasks.Any()
                ? string.Join("", todayTasks.Select(t => $"<li>{t.Title} (Priority: {t.Priority})</li>"))
                : "<li>No tasks due today 🎉</li>";

            var subList = upcomingSubs.Any()
                ? string.Join("", upcomingSubs.Select(s => $"<li>{s.Name} - {s.Amount} {s.Currency} on {s.NextBillingDate:MMM dd}</li>"))
                : "<li>No upcoming renewals</li>";

            var body = $@"
<h2>📋 Your Daily Summary</h2>
<h3>Today's Tasks</h3>
<ul>{taskList}</ul>
<h3>Upcoming Subscriptions</h3>
<ul>{subList}</ul>";

            try
            {
                await _emailService.SendEmailAsync(pref.User.Email, "Your Daily Summary", body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send daily digest to {Email}", pref.User.Email);
            }
        }

        _logger.LogInformation("Daily digest job completed.");
    }
}
