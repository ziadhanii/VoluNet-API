namespace Core.Entities;

public class HoursCertificate : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string VolunteerId { get; set; } = string.Empty;
    public Volunteer Volunteer { get; set; } = null!;
    public string VolunteerName { get; set; } = string.Empty;
    public int TotalHours { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
