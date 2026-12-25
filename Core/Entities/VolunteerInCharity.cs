namespace Core.Entities;

public class VolunteerInCharity : ISoftDeletable, IAuditable
{
    private VolunteerInCharity()
    {
    }

    public string VolunteerId { get; private set; } = string.Empty;

    public Volunteer Volunteer { get; private set; } = null!;

    public string CharityId { get; private set; } = string.Empty;

    public Charity Charity { get; private set; } = null!;

    public DateTime JoinedAt { get; private set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public static VolunteerInCharity Join(string volunteerId, Charity charity, DateTime now)
        => new()
        {
            VolunteerId = volunteerId,
            CharityId = charity.Id,
            Charity = charity,
            JoinedAt = now
        };
}
