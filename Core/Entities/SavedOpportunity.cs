namespace Core.Entities;

public class SavedOpportunity : BaseEntity
{
    public string VolunteerId { get; set; } = string.Empty;
    public Volunteer Volunteer { get; set; } = null!;
    public int OpportunityId { get; set; }
    public Opportunity Opportunity { get; set; } = null!;
}
