namespace Core.DTOs.Charity;

/// <summary>
/// A rejection has to say what was wrong, because that is what the charity is told
/// and what it has to fix.
/// </summary>
public record RejectCharityVerificationRequest(string Reason);
