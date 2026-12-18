namespace Core.DTOs.Attendance;

public class AttendanceProofRequest
{
    public List<ImageUpload> Images { get; set; } = new();
}
