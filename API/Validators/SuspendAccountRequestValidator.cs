namespace API.Validators;

public class SuspendAccountRequestValidator : AbstractValidator<SuspendAccountRequest>
{
    public SuspendAccountRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Give the reason for suspending this account.")
            .MaximumLength(500).WithMessage("The reason cannot exceed 500 characters.");
    }
}
