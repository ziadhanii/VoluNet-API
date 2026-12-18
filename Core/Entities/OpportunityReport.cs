namespace Core.Entities;

public class OpportunityReport : BaseEntity
{
    public int OpportunityId { get; set; }
    public Opportunity Opportunity { get; set; } = null!;
    public string VolunteerId { get; set; } = string.Empty;
    public Volunteer Volunteer { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public string? Details { get; set; }
    public OpportunityReportStatus Status { get; set; } = OpportunityReportStatus.Open;
    public DateTime? ReviewedAt { get; set; }
}
