namespace Core.DTOs.Attendance;

public record ConfirmAttendanceRequest(decimal Hours);

public record RejectAttendanceRequest(string Reason);
