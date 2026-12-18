using System.ComponentModel.DataAnnotations.Schema;

using System.ComponentModel.DataAnnotations.Schema;
namespace Core.Entities;

public class VolunteerInOpportunity : BaseEntity
{
    [ForeignKey("Volunteer")] public string VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; }

    [ForeignKey("Opportunity")] public int OpportunityId { get; set; }
    public Opportunity Opportunity { get; set; }

    public DateTime ApplicationDate { get; set; }
    public VolunteerOpportunityStatus Status { get; set; }
    public int? Rating { get; set; }

    public string? RejectionReason { get; set; } = "لا يوجد";
}
