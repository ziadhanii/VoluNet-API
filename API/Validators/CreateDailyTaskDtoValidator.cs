using Core.DTOs.DailyTask;
using FluentValidation;

namespace API.Validators;

public class CreateDailyTaskDtoValidator : AbstractValidator<CreateDailyTaskRequest>
{
    public CreateDailyTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.Hours)
            .GreaterThan(0).WithMessage("Hours must be greater than zero.");
    }
}
