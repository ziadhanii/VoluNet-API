namespace API.Validators;

public class ReportOpportunityRequestValidator : AbstractValidator<ReportOpportunityRequest>
{
    public ReportOpportunityRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Say why you are reporting this opportunity.")
            .MaximumLength(200).WithMessage("The reason cannot exceed 200 characters.");

        RuleFor(x => x.Details)
            .MaximumLength(2000).WithMessage("Details cannot exceed 2000 characters.");
    }
}
