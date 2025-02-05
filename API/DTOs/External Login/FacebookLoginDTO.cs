namespace API.DTOs.External_Login;

/// <summary>
/// Data Transfer Object (DTO) for handling Facebook login authentication information.
/// This DTO contains the access token obtained after a successful Facebook login attempt.
/// </summary>
public class FacebookLoginDTO
{
    /// <summary>
    /// Gets or sets the access token provided by Facebook after user authentication.
    /// This token is used to authenticate the user and perform actions on their behalf through the Facebook API.
    /// </summary>

    [Required(ErrorMessage = "AccessToken is required")]
    public string AccessToken { get; set; }
}