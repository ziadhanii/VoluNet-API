namespace API.Validators;

public class NotificationFilterRequestValidator : AbstractValidator<NotificationFilterRequest>
{
    public NotificationFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");
    }
}
