namespace API.DTOs.External_Login;

/// <summary>
/// Data Transfer Object (DTO) for handling Google login authentication information.
/// This DTO contains the ID token obtained after a successful Google login attempt.
/// </summary>
public class GoogleLoginDTO
{
    /// <summary>
    /// Gets or sets the ID token provided by Google after user authentication.
    /// The ID token is a JWT token used to authenticate the user and retrieve their profile information.
    /// </summary>
    [Required(ErrorMessage = "IdToken is required")]
    public string IdToken { get; set; }
}