namespace Core.Models.Auth;

/// <summary>
/// Represents a model for a token request containing user credentials.
/// </summary>
public class LoginModel
{
    /// <summary>
    /// Gets or sets the email address of the user requesting the token.
    /// </summary>
    /// <example>user@example.com</example>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the password of the user requesting the token.
    /// </summary>
    /// <example>123456</example>
    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [StringLength(100, ErrorMessage = "Password cannot be longer than 100 characters.")]
    public string Password { get; set; }
}