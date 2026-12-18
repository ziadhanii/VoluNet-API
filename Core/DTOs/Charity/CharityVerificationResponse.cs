namespace Core.DTOs.Charity;

public record CharityVerificationResponse(
    string Status,
    string? DocumentUrl,
    DateTime? SubmittedAt,
    DateTime? DecidedAt,
    string? Reason);
