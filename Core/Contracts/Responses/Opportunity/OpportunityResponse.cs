namespace Core.Contracts.Responses.Opportunity;

public class OpportunityResponse
{
    public int Id { get; set; }
    public required string CharityName { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Location { get; set; }
    public CategoryTypeEnum Category { get; set; }
    public required string PictureUrl { get; set; }
    public int MaxVolunteers { get; set; }
    public int VolunteerCount { get; set; }
    public int TotalHours { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public required string Requirements { get; set; }
}