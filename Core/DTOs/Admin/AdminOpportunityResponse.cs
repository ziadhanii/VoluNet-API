namespace Core.DTOs.Admin;

public record AdminOpportunityResponse(
    int Id,
    string Title,
    string CharityId,
    string CharityName,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsDeleted,
    int Applications);
