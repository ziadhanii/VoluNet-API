namespace API.Validators;

public class VolunteerApplicationFilterRequestValidator : AbstractValidator<VolunteerApplicationFilterRequest>
{
    public VolunteerApplicationFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");
    }
}
