
namespace API.Validators;

public class UpdateProfilePictureFormValidator : AbstractValidator<UpdateProfilePictureForm>
{
    public UpdateProfilePictureFormValidator()
    {
        RuleFor(x => x.Picture)
            .NotNull().WithMessage("Picture file is required.")
            .AllowedPictureExtension();
    }
}
