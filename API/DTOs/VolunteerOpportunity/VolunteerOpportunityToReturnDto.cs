namespace API.DTOs.VolunteerOpportunity;

public class VolunteerOpportunityToReturnDto
{
    public int Id { get; set; }

    public int OpportunityId { get; set; }
    public string OpportunityName { get; set; }

    public string VolunteerId { get; set; }
    public string VolunteerName { get; set; }
    public string VolunteerEmail { get; set; }
    public string VolunteerPhone { get; set; }
    public string Status { get; set; }
    public int TotalVolunteerCount { get; set; }
    public int ApprovedVolunteerCount { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string? RejectionReason { get; set; }
    public string PictureUrl { get; set; }


}