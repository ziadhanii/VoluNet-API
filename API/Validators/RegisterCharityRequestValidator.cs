using Core.DTOs.Auth;
using FluentValidation;

namespace API.Validators;

public class RegisterCharityRequestValidator : AbstractValidator<RegisterCharityRequest>
{
    public RegisterCharityRequestValidator()
    {
        RuleFor(x => x.CharityName)
            .NotEmpty().WithMessage("Charity name is required.")
            .MaximumLength(100).WithMessage("Charity name can't be longer than 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email address.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Password confirmation is required.")
            .Equal(x => x.Password).WithMessage("Passwords do not match.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Invalid phone number.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.");

        RuleFor(x => x.RegistrationNumber)
            .NotEmpty().WithMessage("Registration number is required.");

        RuleFor(x => x.HasAcceptedTerms)
            .Equal(true).WithMessage("Acceptance of terms is required.");
    }
}
