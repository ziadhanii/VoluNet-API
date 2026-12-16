namespace Core.Entities;

public class VolunteerInCharity : ISoftDeletable
{
    public string VolunteerId { get; set; } = string.Empty;
    public Volunteer Volunteer { get; set; } = null!;

    public string CharityId { get; set; } = string.Empty;
    public Charity Charity { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
