namespace API.Validators;

public class OpportunitySpecificationParamsValidator : AbstractValidator<OpportunitySpecificationParams>
{
    public OpportunitySpecificationParamsValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate!.Value)
            .WithMessage("ToDate must be on or after FromDate.")
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);
    }
}
