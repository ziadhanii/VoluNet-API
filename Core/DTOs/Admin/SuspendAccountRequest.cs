namespace Core.DTOs.Admin;

/// <summary>
/// A suspension always says why, because the reason is what the account is told.
/// </summary>
public record SuspendAccountRequest(string Reason);
