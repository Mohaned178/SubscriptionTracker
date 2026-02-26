using FluentValidation;
using SubTracker.Application.DTOs.Tasks;

namespace SubTracker.Application.Validators;

public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Task title is required")
            .MaximumLength(300).WithMessage("Title cannot exceed 300 characters");

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("Due date is required");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid priority level");

        RuleFor(x => x.Frequency)
            .IsInEnum().WithMessage("Invalid frequency");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters")
            .When(x => x.Description != null);
    }
}

public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .MaximumLength(300).WithMessage("Title cannot exceed 300 characters")
            .When(x => x.Title != null);

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid priority level")
            .When(x => x.Priority.HasValue);

        RuleFor(x => x.Frequency)
            .IsInEnum().WithMessage("Invalid frequency")
            .When(x => x.Frequency.HasValue);

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters")
            .When(x => x.Description != null);
    }
}

public class CreateTaskReminderDtoValidator : AbstractValidator<CreateTaskReminderDto>
{
    public CreateTaskReminderDtoValidator()
    {
        RuleFor(x => x.ReminderTime)
            .NotEmpty().WithMessage("Reminder time is required")
            .GreaterThan(DateTime.UtcNow).WithMessage("Reminder time must be in the future");

        RuleFor(x => x.Channel)
            .IsInEnum().WithMessage("Invalid reminder channel");
    }
}
