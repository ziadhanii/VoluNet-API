using Core.DTOs.Attendance;
using FluentValidation;

namespace API.Validators;

public class AttendanceFilterRequestValidator : AbstractValidator<AttendanceFilterRequest>
{
    public AttendanceFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate!.Value)
            .WithMessage("EndDate must be on or after StartDate.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}
