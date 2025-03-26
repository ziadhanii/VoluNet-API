using Core.DTOs;

namespace Core.Interfaces;

public interface IAttendanceService
{
    Task<AttendanceDto> CheckInAsync(string volunteerId, string charityId, string notes = null);
    Task<AttendanceDto> CheckOutAsync(string volunteerId, string charityId, string notes = null);
    Task<(IEnumerable<AttendanceDto> Attendances, int TotalCount)> GetVolunteerAttendanceAsync(
        string volunteerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
    Task<(IEnumerable<AttendanceDto> Attendances, int TotalCount)> GetCharityAttendanceAsync(
        string charityId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
    Task<AttendanceDto?> GetCurrentAttendanceAsync(string volunteerId, string charityId);
}