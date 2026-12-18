namespace Core.DTOs.Opportunity;

public class ReportOpportunityRequest
{
    public required string Reason { get; set; }
    public string? Details { get; set; }
}
