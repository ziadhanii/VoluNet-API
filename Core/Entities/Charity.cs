using Core.Entities.Auth;

namespace Core.Entities;

public class Charity : ISoftDeletable, IAuditable
{
    /// <summary>
    /// The charity's own key, shared with the user's key and used as the foreign
    /// key to it, so existing ids and references stay valid.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    public AppUser User { get; set; } = null!;

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public string? WebsiteUrl { get; set; }
    public string? FacebookLink { get; set; }
    public string? InstagramLink { get; set; }
    public string? RegistrationNumber { get; set; }
    public ICollection<VolunteerInCharity> VolunteerCharities { get; set; } = new List<VolunteerInCharity>();
    public ICollection<Opportunity> VolunteerOpportunities { get; set; } = new List<Opportunity>();

}