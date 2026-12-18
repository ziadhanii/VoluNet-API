using Core.DTOs.Opportunity;
using FluentValidation;

namespace API.Validators;

public class UpdateOpportunityRequestValidator : AbstractValidator<UpdateOpportunityRequest>
{
    public UpdateOpportunityRequestValidator()
    {
        RuleFor(x => x.Title)
            .MaximumLength(100).WithMessage("Title can't exceed 100 characters.")
            .When(x => x.Title is not null);

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description can't exceed 1000 characters.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Location can't exceed 200 characters.")
            .When(x => x.Location is not null);

        RuleFor(x => x.OpportunityPicture)
            .AllowedPictureExtension();

        RuleFor(x => x.MaxVolunteers)
            .GreaterThan(0).WithMessage("MaxVolunteers must be greater than zero.")
            .When(x => x.MaxVolunteers.HasValue);

        RuleFor(x => x.TotalHours)
            .GreaterThan(0).WithMessage("TotalHours must be greater than zero.")
            .When(x => x.TotalHours.HasValue);

        RuleFor(x => x.Requirements)
            .MaximumLength(500).WithMessage("Requirements can't exceed 500 characters.")
            .When(x => x.Requirements is not null);
    }
}
