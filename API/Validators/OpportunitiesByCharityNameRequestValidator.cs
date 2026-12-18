using Core.DTOs.Opportunity;
using FluentValidation;

namespace API.Validators;

public class OpportunitiesByCharityNameRequestValidator : AbstractValidator<OpportunitiesByCharityNameRequest>
{
    public OpportunitiesByCharityNameRequestValidator()
    {
        RuleFor(x => x.CharityName)
            .NotEmpty().WithMessage("CharityName is required.");
    }
}
