namespace API.Validators;

public class UpdateReportStatusRequestValidator : AbstractValidator<UpdateReportStatusRequest>
{
    public UpdateReportStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Unknown report status.");
    }
}
