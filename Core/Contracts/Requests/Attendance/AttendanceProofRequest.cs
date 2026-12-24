namespace Core.Contracts.Requests.Attendance;

public class AttendanceProofRequest
{
    public List<ImageUpload> Images { get; set; } = new();
}
