namespace API.Validators;

public class SubmitCharityVerificationFormValidator : AbstractValidator<SubmitCharityVerificationForm>
{
    public SubmitCharityVerificationFormValidator()
    {
        RuleFor(x => x.Document)
            .NotNull().WithMessage("Attach the verification document.")
            .AllowedPictureExtension();
    }
}
