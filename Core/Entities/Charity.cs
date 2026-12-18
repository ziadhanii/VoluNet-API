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

    /// <summary>
    /// The charity's proof that it exists, and the platform's decision on it. A
    /// charity cannot publish an opportunity until this is Approved.
    /// </summary>
    public CharityVerificationStatus VerificationStatus { get; set; } = CharityVerificationStatus.Unsubmitted;

    public string? VerificationDocumentUrl { get; set; }
    public DateTime? VerificationSubmittedAt { get; set; }
    public DateTime? VerificationDecidedAt { get; set; }
    public string? VerificationReason { get; set; }
    public ICollection<VolunteerInCharity> VolunteerCharities { get; set; } = new List<VolunteerInCharity>();
    public ICollection<Opportunity> VolunteerOpportunities { get; set; } = new List<Opportunity>();

}