using API.Controllers;
using FluentValidation;

namespace API.Validators;

public class QrCodeScanRequestValidator : AbstractValidator<QrCodeScanRequest>
{
    public QrCodeScanRequestValidator()
    {
        RuleFor(x => x.QRCodeData)
            .NotEmpty().WithMessage("QR code data is required.");
    }
}

public class MessageRequestValidator : AbstractValidator<MessageRequest>
{
    public MessageRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message cannot be empty.");
    }
}

public class NotificationRequestValidator : AbstractValidator<NotificationRequest>
{
    public NotificationRequestValidator()
    {
        RuleFor(x => x.VolunteerId)
            .NotEmpty().WithMessage("Volunteer ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(1000).WithMessage("Message cannot exceed 1000 characters.");
    }
}
