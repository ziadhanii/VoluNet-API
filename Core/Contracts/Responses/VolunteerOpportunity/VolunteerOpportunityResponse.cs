namespace Core.Contracts.Responses.VolunteerOpportunity;

public class VolunteerOpportunityResponse
{
    public int Id { get; set; }

    public int OpportunityId { get; set; }
    public required string OpportunityName { get; set; }

    public required string VolunteerId { get; set; }
    public required string VolunteerName { get; set; }
    public required string VolunteerEmail { get; set; }
    public required string VolunteerPhone { get; set; }
    public required string Status { get; set; }
    public int TotalVolunteerCount { get; set; }
    public int ApprovedVolunteerCount { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string? RejectionReason { get; set; }
    public required string PictureUrl { get; set; }
    public required string VolunteerPictureUrl { get; set; }
    public int? Rating { get; set; }
}