namespace API.DTOs.External_Login;

/// <summary>
/// Data Transfer Object (DTO) for handling Twitter login authentication information.
/// This DTO contains the access token and access token secret obtained after a successful Twitter login attempt.
/// </summary>
public class TwitterLoginDTO
{
    /// <summary>
    /// Gets or sets the access token provided by Twitter after user authentication.
    /// This token is used to authenticate the user and perform actions on their behalf through the Twitter API.
    /// </summary>
    [Required(ErrorMessage = "AccessToken is required")]
    public string AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the access token secret provided by Twitter after user authentication.
    /// This secret is used alongside the access token to securely authenticate requests on behalf of the user.
    /// </summary>
    [Required(ErrorMessage = "AccessTokenSecret is required")]
    public string AccessTokenSecret { get; set; }
}