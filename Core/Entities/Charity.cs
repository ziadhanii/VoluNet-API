
namespace Core.Entities;

public class Charity : ISoftDeletable, IAuditable, IHasDomainEvents
{
    public DomainEventCollection DomainEvents { get; } = new();

    
    
    
    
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

    
    
    
    
    public CharityVerificationStatus VerificationStatus { get; private set; } = CharityVerificationStatus.Unsubmitted;

    public string? VerificationDocumentUrl { get; private set; }
    public DateTime? VerificationSubmittedAt { get; private set; }
    public DateTime? VerificationDecidedAt { get; private set; }
    public string? VerificationReason { get; private set; }
    public ICollection<VolunteerInCharity> VolunteerCharities { get; set; } = new List<VolunteerInCharity>();
    public ICollection<Opportunity> VolunteerOpportunities { get; set; } = new List<Opportunity>();

    public static Charity Seed(string id, string registrationNumber, string? websiteUrl,
        CharityVerificationStatus status, DateTime? submittedAt, DateTime? decidedAt, DateTime createdAt)
        => new()
        {
            Id = id,
            RegistrationNumber = registrationNumber,
            WebsiteUrl = websiteUrl,
            VerificationStatus = status,
            VerificationSubmittedAt = submittedAt,
            VerificationDecidedAt = decidedAt,
            CreatedAt = createdAt
        };

    public void SubmitVerification(string documentUrl, DateTime now)
    {
        VerificationStatus = CharityVerificationStatus.Pending;
        VerificationDocumentUrl = documentUrl;
        VerificationSubmittedAt = now;
        VerificationDecidedAt = null;
        VerificationReason = null;
    }

    public void DecideVerification(CharityVerificationStatus decision, string? reason, DateTime now)
    {
        VerificationStatus = decision;
        VerificationDecidedAt = now;
        VerificationReason = reason;
    }
}
