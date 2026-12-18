using Core.DTOs.Opportunity;
using FluentValidation;

namespace API.Validators;

public class CreateOpportunityDtoValidator : AbstractValidator<CreateOpportunityRequest>
{
    public CreateOpportunityDtoValidator()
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
            .NotNull().WithMessage("Picture is required.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("End date must be on or after the start date.");

        RuleFor(x => x.MaxVolunteers)
            .GreaterThan(0).WithMessage("MaxVolunteers must be greater than zero.");

        RuleFor(x => x.TotalHours)
            .GreaterThan(0).WithMessage("TotalHours must be greater than zero.");
    }
}
