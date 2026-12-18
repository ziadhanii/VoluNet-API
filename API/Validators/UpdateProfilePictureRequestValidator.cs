using Core.DTOs.Profile;
using FluentValidation;

namespace API.Validators;

public class UpdateProfilePictureRequestValidator : AbstractValidator<UpdateProfilePictureRequest>
{
    public UpdateProfilePictureRequestValidator()
    {
        RuleFor(x => x.Picture)
            .NotNull().WithMessage("Picture file is required.")
            .AllowedPictureExtension();
    }
}
