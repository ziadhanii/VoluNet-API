namespace Core.DTOs.Attendance;

/// <summary>
/// The charity's side of the agreement: this volunteer attended and this is how
/// many hours it counts for.
/// </summary>
public record ConfirmAttendanceRequest(decimal Hours);

/// <summary>
/// The charity's side when the volunteer did not attend, or the hours cannot be
/// accepted.
/// </summary>
public record RejectAttendanceRequest(string Reason);
