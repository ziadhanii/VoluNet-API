namespace Core.DTOs.Charity;

/// <summary>
/// Where a charity stands with verification, and what the platform said about it.
/// </summary>
public record CharityVerificationResponse(
    string Status,
    string? DocumentUrl,
    DateTime? SubmittedAt,
    DateTime? DecidedAt,
    string? Reason);
