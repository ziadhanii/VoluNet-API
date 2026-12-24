namespace Core.Contracts.Responses.Admin;

public record OpportunityReportResponse(
    int Id,
    int OpportunityId,
    string OpportunityTitle,
    string VolunteerId,
    string VolunteerName,
    string Reason,
    string? Details,
    OpportunityReportStatus Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt);
