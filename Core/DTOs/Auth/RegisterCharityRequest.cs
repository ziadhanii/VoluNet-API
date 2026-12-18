
namespace Core.DTOs.Auth;

/// <summary>
/// Represents the data required to register a new charity.
/// </summary>
public class RegisterCharityRequest
{
    /// <summary>
    /// Gets or sets the name of the charity.
    /// </summary>
    public string CharityName { get; set; }

    /// <summary>
    /// Gets or sets the email address of the charity.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the password for the charity account.
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets the confirmation password to verify the password.
    /// </summary>
    public string ConfirmPassword { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the charity.
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the address of the charity.
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// Gets or sets the Facebook link of the charity.
    /// </summary>
    public string? FacebookLink { get; set; }

    /// <summary>
    /// Gets or sets the Instagram link of the charity.
    /// </summary>
    public string? InstagramLink { get; set; }

    /// <summary>
    /// Gets or sets the website URL of the charity.
    /// </summary>
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// Gets or sets the registration number of the charity.
    /// </summary>
    public string RegistrationNumber { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the charity has accepted the terms and conditions.
    /// </summary>
    public bool HasAcceptedTerms { get; set; } = false;
}
