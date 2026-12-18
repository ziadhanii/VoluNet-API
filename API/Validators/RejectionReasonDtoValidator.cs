using Core.DTOs.VolunteerOpportunity;
using FluentValidation;

namespace API.Validators;

public class RejectionReasonDtoValidator : AbstractValidator<RejectionReasonRequest>
{
    public RejectionReasonDtoValidator()
    {
        RuleFor(x => x.RejectionReason)
            .NotEmpty().WithMessage("Rejection reason cannot be empty.")
            .MaximumLength(500).WithMessage("Rejection reason cannot exceed 500 characters.");
    }
}
