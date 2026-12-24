namespace Core.Contracts.Requests.Admin;

public class UpdateReportStatusRequest
{
    public required OpportunityReportStatus Status { get; set; }
}
