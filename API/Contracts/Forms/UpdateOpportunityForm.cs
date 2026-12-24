namespace API.Contracts.Forms;

public class UpdateOpportunityForm
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public IFormFile? OpportunityPicture { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public CategoryTypeEnum? Category { get; set; }
    public int? MaxVolunteers { get; set; }
    public int? TotalHours { get; set; }
    public string? Requirements { get; set; }

    public UpdateOpportunityRequest ToRequest() => new()
    {
        Title = Title,
        Description = Description,
        Location = Location,
        OpportunityPicture = OpportunityPicture.ToImageUpload(),
        StartDate = StartDate,
        EndDate = EndDate,
        Category = Category,
        MaxVolunteers = MaxVolunteers,
        TotalHours = TotalHours,
        Requirements = Requirements,
    };
}
