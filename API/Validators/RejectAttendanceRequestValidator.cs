namespace API.Validators;

public class RejectAttendanceRequestValidator : AbstractValidator<RejectAttendanceRequest>
{
    public RejectAttendanceRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Give the reason for rejecting this attendance.")
            .MaximumLength(500).WithMessage("The reason cannot exceed 500 characters.");
    }
}
