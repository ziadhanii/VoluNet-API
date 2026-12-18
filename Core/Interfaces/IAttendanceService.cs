using Core.Abstractions;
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
}
