namespace API.Validators;

public class AttendanceProofFormValidator : AbstractValidator<AttendanceProofForm>
{
    public AttendanceProofFormValidator()
    {
        RuleFor(x => x.Images)
            .NotEmpty().WithMessage("Attach at least one proof image.");
    }
}
