
namespace API.Validators;

public class CreateRewardFormValidator : AbstractValidator<CreateRewardForm>
{
    public CreateRewardFormValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.");

        RuleFor(x => x.PointsRequired)
            .GreaterThan(0).WithMessage("Points required must be greater than zero.");

        RuleFor(x => x.RewardImage)
            .AllowedPictureExtension();
    }
}
