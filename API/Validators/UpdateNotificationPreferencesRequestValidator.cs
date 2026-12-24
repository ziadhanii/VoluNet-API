namespace API.Validators;

public class UpdateNotificationPreferencesRequestValidator : AbstractValidator<UpdateNotificationPreferencesRequest>
{
    public UpdateNotificationPreferencesRequestValidator()
    {
        RuleFor(x => x.Preferences)
            .NotNull().WithMessage("Send the preferences you want to store.");

        RuleForEach(x => x.Preferences)
            .ChildRules(preference => preference.RuleFor(p => p.Category)
                .IsInEnum().WithMessage("Unknown notification category."));
    }
}
