namespace Core.Contracts.Responses.Attendance;

public record VolunteerAttendanceRecordResponse(
    string VolunteerId,
    int ScannedEvents,
    int ConfirmedEvents,
    int RejectedEvents,
    int PendingEvents,
    decimal TotalConfirmedHours,
    double AttendanceRate,
    bool IdentityVerified,
    DateTime? IdentityVerifiedAt);
