namespace Core.Errors;

public static class AttendanceErrors
{
    public static readonly Error InvalidQRCode = new("Attendance.InvalidQRCode", "Invalid QR code.", 400);
    public static readonly Error AlreadyCheckedIn = new("Attendance.AlreadyCheckedIn", "Volunteer is already checked in.", 400);
    public static readonly Error NoActiveCheckIn = new("Attendance.NoActiveCheckIn", "No active check-in found.", 400);
    public static readonly Error InvalidCheckInTime = new("Attendance.InvalidCheckInTime", "Check-in time cannot be in the future.", 400);
    public static readonly Error NotFound = new("Attendance.NotFound", "We couldn't find that attendance record.", 404);
    public static readonly Error NotApprovedVolunteer = new("Attendance.NotApprovedVolunteer", "Only a volunteer approved for this opportunity can record attendance.", 403);
    public static readonly Error NotYourEvent = new("Attendance.NotYourEvent", "This attendance belongs to another charity.", 403);
    public static readonly Error AlreadyConfirmed = new("Attendance.AlreadyConfirmed", "This attendance has already been decided.", 400);
    public static readonly Error NotScanned = new("Attendance.NotScanned", "The volunteer has not scanned this event yet.", 400);
    public static readonly Error InvalidHours = new("Attendance.InvalidHours", "The hours must be greater than zero and no more than 24.", 400);
    public static readonly Error TooManyProofs = new("Attendance.TooManyProofs", "You can attach at most three photos to one attendance.", 400);
    public static readonly Error NoProofsSupplied = new("Attendance.NoProofsSupplied", "Attach at least one photo.", 400);
}
