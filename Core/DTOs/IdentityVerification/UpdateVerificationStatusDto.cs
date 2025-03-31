using Core.Enums;

namespace Core.DTOs.IdentityVerification;

public class UpdateVerificationStatusDto
{
    public VerificationStatus Status { get; set; }
    public string? RejectionReason { get; set; }
} 