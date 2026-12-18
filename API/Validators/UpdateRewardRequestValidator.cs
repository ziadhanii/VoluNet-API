using Core.DTOs.Reward;
using FluentValidation;

namespace API.Validators;

public class UpdateRewardRequestValidator : AbstractValidator<UpdateRewardRequest>
{
    public UpdateRewardRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Reward id is required.");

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
