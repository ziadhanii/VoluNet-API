namespace Core.Contracts.Responses.Volunteer;

public record HoursCertificateResponse(
    string Code,
    string VolunteerName,
    int TotalHours,
    DateTime IssuedAt,
    string VerificationPath,
    string FilePath);
