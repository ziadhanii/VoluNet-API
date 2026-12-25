using Core.Errors;

namespace Core.Entities;

public class Opportunity : BaseEntity
{
    private Opportunity()
    {
    }

    public string CharityId { get; private set; } = string.Empty;

    public Charity Charity { get; private set; } = null!;

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string Location { get; private set; } = string.Empty;

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public string? Requirements { get; private set; }

    public string? PictureUrl { get; private set; }

    public CategoryTypeEnum Category { get; private set; }

    public int MaxVolunteers { get; private set; }

    public int TotalHours { get; private set; }

    public ICollection<VolunteerInOpportunity> VolunteerOpportunities { get; private set; } =
        new List<VolunteerInOpportunity>();

    public ICollection<SavedOpportunity> Saves { get; private set; } = new List<SavedOpportunity>();

    public int TotalVolunteerCount => VolunteerOpportunities.Count;

    public int ApprovedVolunteerCount =>
        VolunteerOpportunities.Count(vo => vo.Status == VolunteerOpportunityStatus.Approved);

    public static Result<Opportunity> Publish(Charity charity, OpportunityDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.Title))
            return Result.Failure<Opportunity>(OpportunityErrors.TitleRequired);

        if (string.IsNullOrWhiteSpace(details.Location))
            return Result.Failure<Opportunity>(OpportunityErrors.LocationRequired);

        if (details.MaxVolunteers <= 0)
            return Result.Failure<Opportunity>(OpportunityErrors.InvalidMaxVolunteers);

        if (details.TotalHours <= 0)
            return Result.Failure<Opportunity>(OpportunityErrors.InvalidTotalHours);

        if (details.EndDate < details.StartDate)
            return Result.Failure<Opportunity>(OpportunityErrors.InvalidDateRange);

        return Result.Success(new Opportunity
        {
            CharityId = charity.Id,
            Charity = charity,
            Title = details.Title,
            Description = details.Description,
            Location = details.Location,
            StartDate = details.StartDate,
            EndDate = details.EndDate,
            Requirements = details.Requirements,
            Category = details.Category,
            MaxVolunteers = details.MaxVolunteers,
            TotalHours = details.TotalHours
        });
    }

    public static Opportunity Seed(Charity charity, OpportunityDetails details, DateTime createdAt)
        => new()
        {
            CharityId = charity.Id,
            Charity = charity,
            Title = details.Title,
            Description = details.Description,
            Location = details.Location,
            StartDate = details.StartDate,
            EndDate = details.EndDate,
            Requirements = details.Requirements,
            Category = details.Category,
            MaxVolunteers = details.MaxVolunteers,
            TotalHours = details.TotalHours,
            CreatedAt = createdAt
        };

    public Result Update(OpportunityChanges changes)
    {
        if (changes.MaxVolunteers is <= 0)
            return Result.Failure(OpportunityErrors.InvalidMaxVolunteers);

        if (changes.TotalHours is <= 0)
            return Result.Failure(OpportunityErrors.InvalidTotalHours);

        Title = changes.Title ?? Title;
        Description = changes.Description ?? Description;
        Location = changes.Location ?? Location;
        StartDate = changes.StartDate ?? StartDate;
        EndDate = changes.EndDate ?? EndDate;
        Requirements = changes.Requirements ?? Requirements;
        Category = changes.Category ?? Category;
        MaxVolunteers = changes.MaxVolunteers ?? MaxVolunteers;
        TotalHours = changes.TotalHours ?? TotalHours;

        return Result.Success();
    }

    public void ChangePicture(string? pictureUrl) => PictureUrl = pictureUrl;
}
