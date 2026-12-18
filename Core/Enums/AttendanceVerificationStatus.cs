namespace Core.Enums;

/// <summary>
/// Attendance counts only when both sides agree: the volunteer scanned and the
/// charity confirmed. A scan on its own stays pending.
/// </summary>
public enum AttendanceVerificationStatus
{
    Pending = 0,
    Confirmed = 1,
    Rejected = 2
}
