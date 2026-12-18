using Core.DTOs.Profile;
using FluentValidation;

namespace API.Validators;

public class UpdateVolunteerProfileValidator : AbstractValidator<UpdateVolunteerProfileRequest>
{
    public UpdateVolunteerProfileValidator()
    {
        RuleFor(x => x.FullName)
            .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.")
            .When(x => x.FullName is not null);

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address.")
            .When(x => x.Email is not null);

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Invalid phone number.")
            .When(x => x.PhoneNumber is not null);

        RuleFor(x => x.AvailableVolunteeringHours)
            .GreaterThanOrEqualTo(0).WithMessage("Available volunteering hours cannot be negative.")
            .When(x => x.AvailableVolunteeringHours.HasValue);
    }
}

public class UpdateCharityProfileValidator : AbstractValidator<UpdateCharityProfileRequest>
{
    public UpdateCharityProfileValidator()
    {
        RuleFor(x => x.FullName)
            .MaximumLength(100).WithMessage("Charity name cannot exceed 100 characters.")
            .When(x => x.FullName is not null);

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address.")
            .When(x => x.Email is not null);

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Invalid phone number.")
            .When(x => x.PhoneNumber is not null);
    }
}
