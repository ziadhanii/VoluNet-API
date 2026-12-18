namespace Core.DTOs.Attendance;

public record AttendanceFilterRequest(
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int Page = 1,
    int PageSize = 10);
