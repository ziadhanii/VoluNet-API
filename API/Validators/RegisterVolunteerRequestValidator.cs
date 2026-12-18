
namespace API.Validators;

public class RegisterVolunteerRequestValidator : AbstractValidator<RegisterVolunteerRequest>
{
    public RegisterVolunteerRequestValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name is required.")
            .MaximumLength(100).WithMessage("Display name cannot exceed 100 characters.");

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
            .NotEmpty().WithMessage("Phone number is required.");

        RuleFor(x => x.HasAcceptedTerms)
            .Equal(true).WithMessage("Acceptance of terms is required.");

        RuleFor(x => x.Governorate)
            .IsInEnum().WithMessage("Governorate is required.")
            .NotEqual(Governorate.None).WithMessage("Governorate is required.");
    }
}
