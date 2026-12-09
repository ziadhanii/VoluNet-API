namespace API.DTOs.VolunteerOpportunity;

public class OpportunityApplicationDto
{
    public int OpportunityId { get; set; }
    public required string OpportunityTitle { get; set; }
    public required string Status { get; set; }
    public required string PictureUrl { get; set; }
    public int? Rating { get; set; }
}