using Core.DTOs.Profile;
using FluentValidation;

namespace API.Validators;

public class UpdateCharityProfileRequestValidator : AbstractValidator<UpdateCharityProfileRequest>
{
    public UpdateCharityProfileRequestValidator()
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

        RuleFor(x => x.PictureImage)
            .AllowedPictureExtension();
    }
}
