using Core.Errors;

namespace Core.Entities;

public class DailyTask : BaseEntity
{
    private DailyTask()
    {
    }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int Hours { get; private set; }

    public string? Instructions { get; private set; } = string.Empty;

    public string? Benefits { get; private set; } = string.Empty;

    public string? Location { get; private set; } = string.Empty;

    public string? PictureUrl { get; private set; } = string.Empty;

    public ICollection<VolunteerDailyTask> VolunteerDailyTasks { get; private set; } =
        new List<VolunteerDailyTask>();

    public static Result<DailyTask> Create(DailyTaskDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.Title))
            return Result.Failure<DailyTask>(DailyTaskErrors.TitleRequired);

        if (string.IsNullOrWhiteSpace(details.Description))
            return Result.Failure<DailyTask>(DailyTaskErrors.DescriptionRequired);

        if (details.Hours <= 0)
            return Result.Failure<DailyTask>(DailyTaskErrors.InvalidHours);

        return Result.Success(new DailyTask
        {
            Title = details.Title,
            Description = details.Description,
            Hours = details.Hours,
            Instructions = details.Instructions,
            Benefits = details.Benefits,
            Location = details.Location
        });
    }

    public static DailyTask Seed(DailyTaskDetails details)
        => new()
        {
            Title = details.Title,
            Description = details.Description,
            Hours = details.Hours,
            Instructions = details.Instructions,
            Benefits = details.Benefits,
            Location = details.Location
        };

    public Result Update(DailyTaskChanges changes)
    {
        if (changes.Hours is <= 0)
            return Result.Failure(DailyTaskErrors.InvalidHours);

        Title = changes.Title ?? Title;
        Description = changes.Description ?? Description;
        Hours = changes.Hours ?? Hours;
        Instructions = changes.Instructions ?? Instructions;
        Benefits = changes.Benefits ?? Benefits;
        Location = changes.Location ?? Location;

        return Result.Success();
    }

    public void ChangePicture(string? pictureUrl) => PictureUrl = pictureUrl;
}
