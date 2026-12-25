namespace Core.Common;

public sealed record OpportunityDetails(
    string Title,
    string? Description,
    string Location,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Requirements,
    CategoryTypeEnum Category,
    int MaxVolunteers,
    int TotalHours);

public sealed record OpportunityChanges(
    string? Title,
    string? Description,
    string? Location,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? Requirements,
    CategoryTypeEnum? Category,
    int? MaxVolunteers,
    int? TotalHours);
