namespace Core.Entities;

public class VolunteerInCharity : ISoftDeletable, IAuditable
{
    public string VolunteerId { get; set; } = string.Empty;
    public Volunteer Volunteer { get; set; } = null!;

    public string CharityId { get; set; } = string.Empty;
    public Charity Charity { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
