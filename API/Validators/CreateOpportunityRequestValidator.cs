using Core.DTOs.Opportunity;
using FluentValidation;

namespace API.Validators;

public class CreateOpportunityRequestValidator : AbstractValidator<CreateOpportunityRequest>
{
    public CreateOpportunityRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title can't exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(1000).WithMessage("Description can't exceed 1000 characters.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required.")
            .MaximumLength(200).WithMessage("Location can't exceed 200 characters.");

        RuleFor(x => x.OpportunityPicture)
            .NotNull().WithMessage("Picture is required.")
            .AllowedPictureExtension();

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.");

        RuleFor(x => x.MaxVolunteers)
            .GreaterThan(0).WithMessage("MaxVolunteers must be greater than zero.");

        RuleFor(x => x.TotalHours)
            .GreaterThan(0).WithMessage("TotalHours must be greater than zero.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Category is required.");

        RuleFor(x => x.Requirements)
            .NotEmpty().WithMessage("Requirements is required.")
            .MaximumLength(500).WithMessage("Requirements can't exceed 500 characters.");
    }
}
