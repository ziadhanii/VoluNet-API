namespace Core.DTOs.Auth;

/// <summary>
/// Represents a model for a token request containing user credentials.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Gets or sets the email address of the user requesting the token.
    /// </summary>
    /// <example>user@example.com</example>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the password of the user requesting the token.
    /// </summary>
    /// <example>123456</example>
    public string Password { get; set; }
}