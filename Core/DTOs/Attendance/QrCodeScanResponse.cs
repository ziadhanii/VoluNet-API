namespace Core.DTOs.Attendance;

public record QrCodeScanResponse(string Message, AttendanceDto Attendance);
