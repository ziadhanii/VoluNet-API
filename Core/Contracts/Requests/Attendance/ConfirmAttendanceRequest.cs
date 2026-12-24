namespace Core.Contracts.Requests.Attendance;

public record ConfirmAttendanceRequest(decimal Hours);

public record RejectAttendanceRequest(string Reason);
