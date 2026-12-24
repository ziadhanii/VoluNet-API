namespace API.Validators;

public class AdminOpportunityFilterRequestValidator : AbstractValidator<AdminOpportunityFilterRequest>
{
    public AdminOpportunityFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");
    }
}
