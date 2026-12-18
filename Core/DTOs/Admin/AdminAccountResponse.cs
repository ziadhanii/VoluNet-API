namespace Core.DTOs.Admin;

public record AdminAccountResponse(
    string Id,
    string FullName,
    string Email,
    string PhoneNumber,
    bool IsDeleted,
    DateTime CreatedAt,
    int ActivityCount);
