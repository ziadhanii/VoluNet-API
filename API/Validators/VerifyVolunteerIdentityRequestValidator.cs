namespace API.Validators;

public class VerifyVolunteerIdentityRequestValidator : AbstractValidator<VerifyVolunteerIdentityRequest>
{
    public VerifyVolunteerIdentityRequestValidator()
    {
        RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage("National ID is required.")
            .Must(nationalId => EgyptianNationalId.TryParse(nationalId, out _))
            .WithMessage("That is not a valid Egyptian national ID.");
    }
}
