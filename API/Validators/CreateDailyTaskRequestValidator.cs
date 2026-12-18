using Core.DTOs.DailyTask;
using FluentValidation;

namespace API.Validators;

public class CreateDailyTaskRequestValidator : AbstractValidator<CreateDailyTaskRequest>
{
    public CreateDailyTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.Hours)
            .GreaterThan(0).WithMessage("Hours must be greater than zero.");

        RuleFor(x => x.Instructions)
            .MaximumLength(1000).WithMessage("Instructions cannot exceed 1000 characters.");

        RuleFor(x => x.Benefits)
            .MaximumLength(500).WithMessage("Benefits cannot exceed 500 characters.");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Location cannot exceed 200 characters.");

        RuleFor(x => x.TaskPicture)
            .AllowedPictureExtension();
    }
}
