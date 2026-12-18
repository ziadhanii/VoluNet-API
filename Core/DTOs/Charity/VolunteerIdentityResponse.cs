namespace Core.DTOs.Charity;

public record VolunteerIdentityResponse(
    string VolunteerId,
    DateOnly BirthDate,
    GenderType Gender,
    Governorate? Governorate,
    bool IsForeignResident,
    DateTime VerifiedAt);
