using Core.Enums;

namespace Core.Entities;

public class IdentityVerification : BaseEntity
{
    public string PictureUrl { get; set; }
    public DocumentType DocumentType { get; set; }
    public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;
    public DateTime? VerificationDate { get; set; }
    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
    public string? RejectionReason { get; set; }
    
    public string VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; }
} 

public enum DocumentType
{
    ID = 1,
    Passport = 2
}