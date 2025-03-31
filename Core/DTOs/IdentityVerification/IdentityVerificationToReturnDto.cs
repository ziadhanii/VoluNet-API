using Core.Entities;
using Core.Enums;

namespace Infrastructure.Services;

public class IdentityVerificationToReturnDto
{
    public int Id { get; set; }
    public string PictureUrl { get; set; }
    public DocumentType DocumentType { get; set; }
    public DateTime SubmissionDate { get; set; }
    public DateTime? VerificationDate { get; set; }
    public VerificationStatus Status { get; set; }
    public string? RejectionReason { get; set; }
}