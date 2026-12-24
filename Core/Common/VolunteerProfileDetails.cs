namespace Core.Common;

public sealed record VolunteerProfileDetails(
    DateTime? DateOfBirth,
    GenderType? Gender,
    Governorate? Governorate,
    string? City,
    string? Bio,
    string? FacebookProfile,
    string? WhatsAppNumber,
    EducationType? Education,
    int? AvailableVolunteeringHours,
    IReadOnlyCollection<InterestType>? Interests);
