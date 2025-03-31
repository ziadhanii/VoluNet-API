using Core.Entities;

namespace Core.DTOs.IdentityVerification;

public class SubmitIdentityVerificationDto
{
    public DocumentType DocumentType { get; set; } 
    public IFormFile Picture { get; set; }
} 