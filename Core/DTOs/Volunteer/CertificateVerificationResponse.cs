namespace Core.DTOs.Volunteer;

public record CertificateVerificationResponse(
    string Code,
    string VolunteerName,
    int TotalHours,
    DateTime IssuedAt,
    bool IsValid);
