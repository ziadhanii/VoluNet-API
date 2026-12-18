namespace Core.DTOs.Volunteer;

public record HoursCertificateResponse(
    string Code,
    string VolunteerName,
    int TotalHours,
    DateTime IssuedAt,
    string VerificationPath,
    string FilePath);
