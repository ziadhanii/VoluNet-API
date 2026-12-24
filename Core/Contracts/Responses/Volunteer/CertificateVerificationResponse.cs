namespace Core.Contracts.Responses.Volunteer;

public record CertificateVerificationResponse(
    string Code,
    string VolunteerName,
    int TotalHours,
    DateTime IssuedAt,
    bool IsValid);
