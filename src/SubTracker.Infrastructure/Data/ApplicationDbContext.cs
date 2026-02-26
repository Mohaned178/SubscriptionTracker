using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SubTracker.Domain.Models;

namespace SubTracker.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<SubscriptionHistory> SubscriptionHistories { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<UserTask> UserTasks { get; set; }
    public DbSet<TaskReminder> TaskReminders { get; set; }
    public DbSet<NotificationPreference> NotificationPreferences { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<SubscriptionTag> SubscriptionTags { get; set; }
    public DbSet<PriceChangeHistory> PriceChangeHistories { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Subscriptions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Notifications)
            .WithOne(n => n.User)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Category>()
            .HasMany(c => c.Subscriptions)
            .WithOne(s => s.Category)
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Subscription>()
            .HasMany(s => s.History)
            .WithOne(h => h.Subscription)
            .HasForeignKey(h => h.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Notification>()
            .HasOne(n => n.Subscription)
            .WithMany()
            .HasForeignKey(n => n.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Subscription>()
            .HasIndex(s => s.UserId);

        builder.Entity<Subscription>()
            .HasIndex(s => s.NextBillingDate);

        builder.Entity<Notification>()
            .HasIndex(n => n.UserId);

        builder.Entity<Notification>()
            .HasIndex(n => new { n.UserId, n.IsRead });

        builder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Tasks)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserTask>()
            .HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<UserTask>()
            .HasMany(t => t.Reminders)
            .WithOne(r => r.Task)
            .HasForeignKey(r => r.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserTask>()
            .HasIndex(t => t.UserId);

        builder.Entity<UserTask>()
            .HasIndex(t => t.DueDate);

        builder.Entity<UserTask>()
            .HasIndex(t => new { t.UserId, t.IsCompleted });

        builder.Entity<Budget>()
            .HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Budget>()
            .HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Budget>()
            .HasIndex(b => new { b.UserId, b.CategoryId })
            .IsUnique();


        builder.Entity<Tag>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Tag>()
            .HasIndex(t => new { t.UserId, t.Name })
            .IsUnique();


        builder.Entity<SubscriptionTag>()
            .HasKey(st => new { st.SubscriptionId, st.TagId });

        builder.Entity<SubscriptionTag>()
            .HasOne(st => st.Subscription)
            .WithMany(s => s.SubscriptionTags)
            .HasForeignKey(st => st.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SubscriptionTag>()
            .HasOne(st => st.Tag)
            .WithMany(t => t.SubscriptionTags)
            .HasForeignKey(st => st.TagId)
            .OnDelete(DeleteBehavior.ClientCascade);


        builder.Entity<PriceChangeHistory>()
            .HasOne(p => p.Subscription)
            .WithMany()
            .HasForeignKey(p => p.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Entity<AuditLog>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<AuditLog>()
            .HasIndex(a => a.UserId);

        builder.Entity<AuditLog>()
            .HasIndex(a => a.Timestamp);
    }
}
