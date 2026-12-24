using Core.Contracts.Requests.Attendance;

using Core.Contracts.Requests.Attendance;
namespace Core.Interfaces;

public interface IAttendanceService
{
    Task<Result<byte[]>> ExportOpportunityReportAsync(int opportunityId, string? charityId);

    Task<Result<AttendanceDto>> CheckInAsync(string volunteerId, string charityId, string? notes = null);
    Task<Result<AttendanceDto>> CheckOutAsync(string volunteerId, string charityId, string? notes = null);
    Task<Result<(IEnumerable<AttendanceDto> Attendances, int TotalCount)>> GetVolunteerAttendanceAsync(
        string volunteerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
    Task<Result<(IEnumerable<AttendanceDto> Attendances, int TotalCount)>> GetCharityAttendanceAsync(
        string charityId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
    Task<AttendanceDto?> GetCurrentAttendanceAsync(string volunteerId, string charityId);

    
    
    
    Task<Result<EventQrResponse>> CreateEventQrAsync(int opportunityId, string? charityId);
    Task<Result<AttendanceDto>> ScanEventAsync(string payload, string? volunteerId, string? notes = null);
    Task<Result<AttendanceDto>> ConfirmAttendanceAsync(int attendanceId, decimal hours, string? charityId);
    Task<Result<AttendanceDto>> RejectAttendanceAsync(int attendanceId, string reason, string? charityId);
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string volunteerId);

    
    Task<Result<List<AttendanceDto>>> GetPendingAttendanceAsync(int opportunityId, string? charityId);

    Task<Result<AttendanceDto>> AddProofsAsync(int attendanceId, IReadOnlyList<ImageUpload> images,
        string? volunteerId);

    
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordForCharityAsync(string volunteerId,
        string? charityId);
}
