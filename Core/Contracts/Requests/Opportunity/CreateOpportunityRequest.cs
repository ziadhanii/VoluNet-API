namespace Core.Contracts.Requests.Opportunity;

public class CreateOpportunityRequest
{
    
    
    
    
    public required string Title { get; set; }

    
    
    
    
    public required string Description { get; set; }

    
    
    
    
    public required string Location { get; set; }

    
    
    
    
    public required ImageUpload? OpportunityPicture { get; set; }

    
    
    
    
    public required DateOnly StartDate { get; set; }

    
    
    
    
    public required DateOnly EndDate { get; set; }

    
    
    
    
    public required int MaxVolunteers { get; set; }

    
    
    
    
    public required int TotalHours { get; set; }

    
    
    
    
    public required CategoryTypeEnum Category { get; set; }

    
    
    
    
    public required string Requirements { get; set; }
}