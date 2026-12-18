using Core.DTOs.Attendance;
using Core.DTOs.Auth;
using Core.DTOs.Chatbot;
using Core.DTOs.Opportunity;
using Core.DTOs.Profile;
using Core.DTOs.Volunteer;
using Core.DTOs.VolunteerOpportunity;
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

public class AttendanceFilterRequestValidator : AbstractValidator<AttendanceFilterRequest>
{
    public AttendanceFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate!.Value)
            .WithMessage("EndDate must be on or after StartDate.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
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

public class SendNotificationRequestValidator : AbstractValidator<SendNotificationRequest>
{
    public SendNotificationRequestValidator()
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

public class ForgotPasswordRequestValidator : AbstractValidator<ForgotPasswordRequest>
{
    public ForgotPasswordRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email address.");
    }
}

public class RateVolunteerRequestValidator : AbstractValidator<RateVolunteerRequest>
{
    public RateVolunteerRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");
    }
}

public class OpportunitiesByCharityNameValidator : AbstractValidator<OpportunitiesByCharityNameRequest>
{
    public OpportunitiesByCharityNameValidator()
    {
        RuleFor(x => x.CharityName)
            .NotEmpty().WithMessage("CharityName is required.");
    }
}

public class UpdateProfilePictureDtoValidator : AbstractValidator<UpdateProfilePictureRequest>
{
    public UpdateProfilePictureDtoValidator()
    {
        RuleFor(x => x.Picture)
            .NotNull().WithMessage("Picture file is required.");
    }
}
