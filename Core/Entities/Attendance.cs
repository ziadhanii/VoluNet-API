
namespace Core.Entities;

public class Attendance : BaseEntity
{
    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string VolunteerId { get; set; } = string.Empty;

    public string CharityId { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public Volunteer Volunteer { get; set; } = null!;

    public Charity Charity { get; set; } = null!;
}
