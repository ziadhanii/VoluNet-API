namespace API.Validators;

public class CreateOpportunityRequestValidator : AbstractValidator<CreateOpportunityRequest>
{
    public CreateOpportunityRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(150).WithMessage("Title cannot exceed 150 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required.");

        RuleFor(x => x.Requirements)
            .NotEmpty().WithMessage("Requirements are required.");

        RuleFor(x => x.MaxVolunteers)
            .GreaterThan(0).WithMessage("Max volunteers must be greater than zero.");

        RuleFor(x => x.TotalHours)
            .GreaterThan(0).WithMessage("Total hours must be greater than zero.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Category is required.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("End date cannot be before the start date.");
    }
}
