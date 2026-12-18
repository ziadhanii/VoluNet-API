namespace Core.DTOs.Admin;

public record AdminCharityDetailResponse(
    string Id,
    string FullName,
    string Email,
    string PhoneNumber,
    string? Address,
    string? RegistrationNumber,
    string Verification,
    string? VerificationDocumentUrl,
    bool IsDeleted,
    DateTime CreatedAt,
    int Opportunities,
    int Volunteers);
