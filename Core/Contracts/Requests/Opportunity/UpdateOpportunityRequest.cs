namespace Core.Contracts.Requests.Opportunity;

public class UpdateOpportunityRequest
{
    
    
    
    
    public string? Title { get; set; }

    
    
    
    
    public string? Description { get; set; }

    
    
    
    
    public string? Location { get; set; }

    
    
    
    
    public ImageUpload? OpportunityPicture { get; set; }

    
    
    
    
    public DateOnly? StartDate { get; set; }

    
    
    
    
    public DateOnly? EndDate { get; set; }

    
    
    
    
    public CategoryTypeEnum? Category { get; set; }

    
    
    
    
    public int? MaxVolunteers { get; set; }

    
    
    
    
    public int? TotalHours { get; set; }

    
    
    
    
    public string? Requirements { get; set; }
}