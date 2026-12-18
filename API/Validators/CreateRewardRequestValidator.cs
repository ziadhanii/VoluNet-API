using Core.DTOs.Reward;
using FluentValidation;

namespace API.Validators;

public class CreateRewardRequestValidator : AbstractValidator<CreateRewardRequest>
{
    public CreateRewardRequestValidator()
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
