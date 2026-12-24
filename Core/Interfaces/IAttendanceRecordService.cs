namespace Core.Interfaces;

public interface IAttendanceRecordService
{
    Task<Result<byte[]>> ExportOpportunityReportAsync(int opportunityId, string? charityId);
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string? volunteerId);

    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordForCharityAsync(string volunteerId,
        string? charityId);

    Task<Result<PagedResponse<AttendanceResponse>>> GetAttendanceAsync(AttendanceFilterRequest request,
        string? userId, bool isVolunteer);
}
