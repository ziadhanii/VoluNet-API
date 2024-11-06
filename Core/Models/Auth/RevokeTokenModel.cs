namespace Core.Models.Auth;

/// <summary>
/// Represents a model for revoking a token.
/// </summary>
public class RevokeTokenModel
{
    /// <summary>
    /// Gets or sets the token to be revoked.
    /// </summary>
    public string? Token { get; set; }
}