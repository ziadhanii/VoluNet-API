namespace Core.Abstractions.Errors;

public static class AttendanceErrors
{
    public static readonly Error InvalidQRCode = new("Attendance.InvalidQRCode", "Invalid QR code.", 400);
    public static readonly Error AlreadyCheckedIn = new("Attendance.AlreadyCheckedIn", "Volunteer is already checked in.", 400);
    public static readonly Error NoActiveCheckIn = new("Attendance.NoActiveCheckIn", "No active check-in found.", 400);
    public static readonly Error InvalidCheckInTime = new("Attendance.InvalidCheckInTime", "Check-in time cannot be in the future.", 400);
}
