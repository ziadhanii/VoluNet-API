namespace Core.Contracts.Responses.Charity;

public record CharityVerificationResponse(
    string Status,
    string? DocumentUrl,
    DateTime? SubmittedAt,
    DateTime? DecidedAt,
    string? Reason);
