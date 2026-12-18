using Core.DTOs.VolunteerOpportunity;
using FluentValidation;

namespace API.Validators;

public class RateVolunteerRequestValidator : AbstractValidator<RateVolunteerRequest>
{
    public RateVolunteerRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");
    }
}
