namespace Core.Contracts.Responses.Admin;

public record AdminVolunteerDetailResponse(
    string Id,
    string FullName,
    string Email,
    string PhoneNumber,
    string? City,
    bool IsDeleted,
    DateTime CreatedAt,
    int Applications,
    int ConfirmedAttendances,
    decimal ConfirmedHours);
