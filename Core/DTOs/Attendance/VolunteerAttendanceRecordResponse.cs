namespace Core.DTOs.Attendance;

/// <summary>
/// What a volunteer actually did, from verified attendance only.
/// </summary>
public record VolunteerAttendanceRecordResponse(
    string VolunteerId,
    int ScannedEvents,
    int ConfirmedEvents,
    int RejectedEvents,
    int PendingEvents,
    decimal TotalConfirmedHours,
    double AttendanceRate);
