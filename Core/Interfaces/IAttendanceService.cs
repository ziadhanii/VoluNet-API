using Core.Contracts.Requests.Attendance;

using Core.Contracts.Requests.Attendance;
namespace Core.Interfaces;

public interface IAttendanceService
{
    Task<Result<byte[]>> ExportOpportunityReportAsync(int opportunityId, string? charityId);

    Task<Result<AttendanceResponse>> CheckInAsync(string volunteerId, string charityId, string? notes = null);
    Task<Result<AttendanceResponse>> CheckOutAsync(string volunteerId, string charityId, string? notes = null);
    Task<Result<(IEnumerable<AttendanceResponse> Attendances, int TotalCount)>> GetVolunteerAttendanceAsync(
        string volunteerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
    Task<Result<(IEnumerable<AttendanceResponse> Attendances, int TotalCount)>> GetCharityAttendanceAsync(
        string charityId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
    Task<AttendanceResponse?> GetCurrentAttendanceAsync(string volunteerId, string charityId);

    
    
    
    Task<Result<EventQrResponse>> CreateEventQrAsync(int opportunityId, string? charityId);
    Task<Result<AttendanceResponse>> ScanEventAsync(string payload, string? volunteerId, string? notes = null);
    Task<Result<AttendanceResponse>> ConfirmAttendanceAsync(int attendanceId, decimal hours, string? charityId);
    Task<Result<AttendanceResponse>> RejectAttendanceAsync(int attendanceId, string reason, string? charityId);
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string? volunteerId);

    
    Task<Result<List<AttendanceResponse>>> GetPendingAttendanceAsync(int opportunityId, string? charityId);

    Task<Result<AttendanceResponse>> AddProofsAsync(int attendanceId, IReadOnlyList<ImageUpload> images,
        string? volunteerId);

    
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordForCharityAsync(string volunteerId,
        string? charityId);

    Task<Result<QrCodeScanResponse>> ScanCharityQrAsync(QrCodeScanRequest request, string? volunteerId);

    Task<Result<PagedResponse<AttendanceResponse>>> GetAttendanceAsync(AttendanceFilterRequest request,
        string? userId, bool isVolunteer);
}
