using Core.Common;
using Core.DTOs.Attendance;

namespace Core.Interfaces;

public interface IAttendanceService
{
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

    // Attendance for a specific opportunity: the charity shows a rotating code,
    // the volunteer scans it on arrival and on departure, and the charity confirms
    // or rejects afterwards. Both sides are required before it counts.
    Task<Result<EventQrResponse>> CreateEventQrAsync(int opportunityId, string? charityId);
    Task<Result<AttendanceDto>> ScanEventAsync(string payload, string? volunteerId, string? notes = null);
    Task<Result<AttendanceDto>> ConfirmAttendanceAsync(int attendanceId, decimal hours, string? charityId);
    Task<Result<AttendanceDto>> RejectAttendanceAsync(int attendanceId, string reason, string? charityId);
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string volunteerId);

    /// <summary>Attendance waiting for this charity to confirm it, for one event.</summary>
    Task<Result<List<AttendanceDto>>> GetPendingAttendanceAsync(int opportunityId, string? charityId);

    /// <summary>The same verified record, read by a charity before it approves an application.</summary>
    Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordForCharityAsync(string volunteerId,
        string? charityId);
}
