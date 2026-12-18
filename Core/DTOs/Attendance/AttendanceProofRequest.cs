namespace Core.DTOs.Attendance;

public class AttendanceProofRequest
{
    public List<IFormFile> Images { get; set; } = new();
}
