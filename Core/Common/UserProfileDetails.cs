namespace Core.Common;

public sealed record UserProfileDetails(
    string? FullName,
    string? UserName,
    string? Email,
    string? PhoneNumber,
    string? Address,
    string? Description);
