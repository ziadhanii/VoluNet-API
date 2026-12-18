using System.ComponentModel.DataAnnotations.Schema;

using System.ComponentModel.DataAnnotations.Schema;
namespace Core.Entities;

public class VolunteerInOpportunity : BaseEntity
{
    public string VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; }

    public int OpportunityId { get; set; }
    public Opportunity Opportunity { get; set; }

    public DateTime ApplicationDate { get; set; }
    public VolunteerOpportunityStatus Status { get; set; }
    public int? Rating { get; set; }

    public string? RejectionReason { get; set; } = "لا يوجد";
}
