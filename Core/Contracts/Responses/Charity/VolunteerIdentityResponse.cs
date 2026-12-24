namespace Core.Contracts.Responses.Charity;

public record VolunteerIdentityResponse(
    string VolunteerId,
    DateOnly BirthDate,
    GenderType Gender,
    Governorate? Governorate,
    bool IsForeignResident,
    DateTime VerifiedAt);
