namespace Core.DTOs.Auth;

/// <summary>
/// Represents a model for revoking a token.
/// </summary>
public class RevokeTokenRequest
{
    /// <summary>
    /// Gets or sets the token to be revoked.
    /// </summary>
    public string? Token { get; set; }
}