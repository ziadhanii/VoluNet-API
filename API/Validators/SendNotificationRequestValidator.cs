using Core.DTOs.Volunteer;
using FluentValidation;

namespace API.Validators;

public class SendNotificationRequestValidator : AbstractValidator<SendNotificationRequest>
{
    public SendNotificationRequestValidator()
    {
        RuleFor(x => x.VolunteerId)
            .NotEmpty().WithMessage("Volunteer ID is required.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Notification type is invalid.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(1000).WithMessage("Message cannot exceed 1000 characters.");
    }
}
