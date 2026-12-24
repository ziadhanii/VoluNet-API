
namespace Core.Contracts.Requests.Attendance;

public class AttendanceFilterRequest : PagedRequest
{
    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}
