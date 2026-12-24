namespace API.Validators;

public class RevokeTokenRequestValidator : AbstractValidator<RevokeTokenRequest>
{
    public RevokeTokenRequestValidator()
    {
        RuleFor(x => x.Token)
            .MaximumLength(500).WithMessage("The token is too long.")
            .When(x => x.Token is not null);
    }
}
