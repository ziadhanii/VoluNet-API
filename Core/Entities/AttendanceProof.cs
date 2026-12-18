namespace Core.Entities;

public class AttendanceProof
{
    public int Id { get; set; }
    public int AttendanceId { get; set; }
    public Attendance Attendance { get; set; } = null!;
    public string ImageUrl { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
}
