namespace API.Contracts.Forms;

public class CreateOpportunityForm
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Location { get; set; }
    public IFormFile? OpportunityPicture { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int MaxVolunteers { get; set; }
    public int TotalHours { get; set; }
    public CategoryTypeEnum Category { get; set; }
    public string Requirements { get; set; }

    public CreateOpportunityRequest ToRequest() => new()
    {
        Title = Title,
        Description = Description,
        Location = Location,
        OpportunityPicture = OpportunityPicture.ToImageUpload(),
        StartDate = StartDate,
        EndDate = EndDate,
        MaxVolunteers = MaxVolunteers,
        TotalHours = TotalHours,
        Category = Category,
        Requirements = Requirements,
    };
}
