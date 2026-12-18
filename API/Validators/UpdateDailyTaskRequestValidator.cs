using Core.DTOs.DailyTask;
using FluentValidation;

namespace API.Validators;

public class UpdateDailyTaskRequestValidator : AbstractValidator<UpdateDailyTaskRequest>
{
    public UpdateDailyTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.")
            .When(x => x.Title is not null);

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Hours)
            .GreaterThan(0).WithMessage("Hours must be greater than zero.")
            .When(x => x.Hours.HasValue);

        RuleFor(x => x.Instructions)
            .MaximumLength(1000).WithMessage("Instructions cannot exceed 1000 characters.")
            .When(x => x.Instructions is not null);

        RuleFor(x => x.Benefits)
            .MaximumLength(500).WithMessage("Benefits cannot exceed 500 characters.")
            .When(x => x.Benefits is not null);

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Location cannot exceed 200 characters.")
            .When(x => x.Location is not null);

        RuleFor(x => x.TaskPicture)
            .AllowedPictureExtension();
    }
}
