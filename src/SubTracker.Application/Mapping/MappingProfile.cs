using AutoMapper;
using SubTracker.Application.DTOs.Auth;
using SubTracker.Application.DTOs.Categories;
using SubTracker.Application.DTOs.Notifications;
using SubTracker.Application.DTOs.Profile;
using SubTracker.Application.DTOs.Subscriptions;
using SubTracker.Application.DTOs.Tasks;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Enums;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryResponseDto>();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<Subscription, SubscriptionResponseDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category.Icon))
            .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Category.Color))
            .ForMember(d => d.BillingCycle, o => o.MapFrom(s => s.BillingCycle.ToString()))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.DaysOverdue, o => o.MapFrom(s =>
                s.Status == SubscriptionStatus.Overdue
                    ? (int)(DateTime.UtcNow.Date - s.NextBillingDate.Date).TotalDays
                    : 0))
            .ForMember(d => d.TrialDaysRemaining, o => o.MapFrom(s =>
                s.IsTrial && s.TrialEndDate.HasValue
                    ? Math.Max(0, (int)(s.TrialEndDate.Value.Date - DateTime.UtcNow.Date).TotalDays)
                    : (int?)null))
            .ForMember(d => d.Tags, o => o.MapFrom(s =>
                s.SubscriptionTags.Select(st => new SubscriptionTagDto
                {
                    Id = st.Tag.Id,
                    Name = st.Tag.Name,
                    Color = st.Tag.Color
                }).ToList()));
        CreateMap<CreateSubscriptionDto, Subscription>();
        CreateMap<Subscription, CalendarEventDto>()
            .ForMember(d => d.Title, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.Start, o => o.MapFrom(s => s.NextBillingDate))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category.Icon))
            .ForMember(d => d.BackgroundColor, o => o.MapFrom(s => GetStatusColor(s.Status)))
            .ForMember(d => d.BorderColor, o => o.MapFrom(s => GetStatusColor(s.Status)));
        CreateMap<Notification, NotificationResponseDto>()
            .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()))
            .ForMember(d => d.SubscriptionName, o => o.MapFrom(s =>
                s.Subscription != null ? s.Subscription.Name : null));
        CreateMap<ApplicationUser, AuthResponseDto>()
            .ForMember(d => d.UserId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? ""))
            .ForMember(d => d.Success, o => o.Ignore())
            .ForMember(d => d.Token, o => o.Ignore())
            .ForMember(d => d.Expiration, o => o.Ignore())
            .ForMember(d => d.FullName, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.Message, o => o.Ignore());
        CreateMap<Subscription, SubscriptionAdminDto>()
            .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.User.Email ?? ""))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
        CreateMap<UpdateProfileDto, UserProfile>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.UserId, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.ProfilePicture, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<CreateTaskDto, UserTask>();
        CreateMap<UserTask, TaskResponseDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
            .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category != null ? s.Category.Icon : null))
            .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Category != null ? s.Category.Color : null));
        CreateMap<CreateTaskReminderDto, TaskReminder>();
        CreateMap<TaskReminder, TaskReminderDto>();
    }
    private static string GetStatusColor(SubscriptionStatus status) => status switch
    {
        SubscriptionStatus.Paid => "#4CAF50",
        SubscriptionStatus.DueSoon => "#FFC107",
        SubscriptionStatus.DueToday => "#2196F3",
        SubscriptionStatus.Overdue => "#F44336",
        SubscriptionStatus.Active => "#2196F3",
        SubscriptionStatus.Paused => "#9C27B0",
        SubscriptionStatus.Cancelled => "#757575",
        _ => "#9E9E9E"
    };
}
