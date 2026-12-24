namespace Core.Interfaces;

public interface IAttendanceVerificationService
{
    Task<Result<AttendanceResponse>> ConfirmAttendanceAsync(int attendanceId, decimal hours, string? charityId);
    Task<Result<AttendanceResponse>> RejectAttendanceAsync(int attendanceId, string reason, string? charityId);
    Task<Result<List<AttendanceResponse>>> GetPendingAttendanceAsync(int opportunityId, string? charityId);

    Task<Result<AttendanceResponse>> AddProofsAsync(int attendanceId, IReadOnlyList<ImageUpload> images,
        string? volunteerId);
}
