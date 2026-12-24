namespace Core.Contracts.Responses.VolunteerOpportunity;

public record ApplicationVolunteerRecordResponse(
    int ApplicationId,
    string VolunteerId,
    string FullName,
    int ScannedEvents,
    int ConfirmedEvents,
    int RejectedEvents,
    int PendingEvents,
    decimal TotalConfirmedHours,
    double AttendanceRate,
    bool IdentityVerified,
    DateTime? IdentityVerifiedAt);
