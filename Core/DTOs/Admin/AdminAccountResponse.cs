namespace Core.DTOs.Admin;

/// <summary>
/// One account as an administrator sees it: who it is, whether it is still active,
/// and what it has done.
/// </summary>
public record AdminAccountResponse(
    string Id,
    string FullName,
    string Email,
    string PhoneNumber,
    bool IsDeleted,
    DateTime CreatedAt,
    int ActivityCount);
