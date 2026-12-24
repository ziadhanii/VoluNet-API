namespace Core.Contracts.Requests.Opportunity;

public class ReportOpportunityRequest
{
    public required string Reason { get; set; }
    public string? Details { get; set; }
}
