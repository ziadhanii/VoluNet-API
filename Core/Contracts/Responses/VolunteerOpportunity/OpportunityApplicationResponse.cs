namespace Core.Contracts.Responses.VolunteerOpportunity;

public class OpportunityApplicationResponse
{
    public int OpportunityId { get; set; }
    public required string OpportunityTitle { get; set; }
    public required string Status { get; set; }
    public required string PictureUrl { get; set; }
    public int? Rating { get; set; }
}