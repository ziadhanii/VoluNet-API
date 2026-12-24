namespace Core.Contracts.Responses.Attendance;

public record QrCodeScanResponse(string Message, AttendanceResponse Attendance);
