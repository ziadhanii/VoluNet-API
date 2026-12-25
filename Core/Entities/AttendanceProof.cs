namespace Core.Entities;

public class AttendanceProof
{
    private AttendanceProof()
    {
    }

    public int Id { get; private set; }

    public int AttendanceId { get; private set; }

    public Attendance Attendance { get; private set; } = null!;

    public string ImageUrl { get; private set; } = string.Empty;

    public DateTime UploadedAt { get; private set; }

    public static AttendanceProof Upload(Attendance attendance, string imageUrl, DateTime now)
        => new()
        {
            Attendance = attendance,
            ImageUrl = imageUrl,
            UploadedAt = now
        };
}
