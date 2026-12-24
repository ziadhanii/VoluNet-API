namespace API.Validators;

public class AuditFilterRequestValidator : AbstractValidator<AuditFilterRequest>
{
    public AuditFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From!.Value)
            .WithMessage("To must be on or after From.")
            .When(x => x.From.HasValue && x.To.HasValue);
    }
}
