namespace API.Validators;

public class ConfirmAttendanceRequestValidator : AbstractValidator<ConfirmAttendanceRequest>
{
    public ConfirmAttendanceRequestValidator()
    {
        RuleFor(x => x.Hours)
            .GreaterThanOrEqualTo(0).WithMessage("Confirmed hours cannot be negative.");
    }
}
