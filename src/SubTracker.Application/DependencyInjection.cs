using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SubTracker.Application.Interfaces;
using SubTracker.Application.Mapping;
using SubTracker.Application.Services;
using SubTracker.Application.Validators;

namespace SubTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IExportService, ExportService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IAuditService, AuditService>();

        return services;
    }
}
