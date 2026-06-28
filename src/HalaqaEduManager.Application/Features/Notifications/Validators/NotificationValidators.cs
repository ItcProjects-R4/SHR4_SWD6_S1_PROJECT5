using FluentValidation;
using HalaqaEduManager.Application.Features.Notifications.Commands;

namespace HalaqaEduManager.Application.Features.Notifications.Validators;

public class SendNotificationCommandValidator : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Notification title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Notification message is required.")
            .MaximumLength(2000).WithMessage("Message must not exceed 2000 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid notification type.");
    }
}

public class SendNotificationsCommandValidator : AbstractValidator<SendNotificationsCommand>
{
    public SendNotificationsCommandValidator()
    {
        RuleFor(x => x.UserIds)
            .NotEmpty().WithMessage("At least one recipient is required.");

        RuleForEach(x => x.UserIds)
            .NotEmpty().WithMessage("Recipient user ID must be valid.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Notification title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Notification message is required.")
            .MaximumLength(2000).WithMessage("Message must not exceed 2000 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid notification type.");
    }
}
