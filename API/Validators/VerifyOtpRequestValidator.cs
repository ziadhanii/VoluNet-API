using Core.DTOs.Auth;
using FluentValidation;

namespace API.Validators;

public class VerifyOtpRequestValidator : AbstractValidator<VerifyOtpRequest>
{
    public VerifyOtpRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email address.");

        RuleFor(x => x.Otp)
            .NotEmpty().WithMessage("OTP is required.");
    }
}
