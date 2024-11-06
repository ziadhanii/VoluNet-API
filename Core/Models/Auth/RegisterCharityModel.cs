using System.ComponentModel.DataAnnotations;

namespace Core.Models.Auth;

/// <summary>
/// Represents the data required to register a new charity.
/// </summary>
public class RegisterCharityModel
{
    /// <summary>
    /// Gets or sets the name of the charity.
    /// </summary>
    [Required]
    [StringLength(100, ErrorMessage = "Charity name can't be longer than 100 characters.")]
    public string CharityName { get; set; }

    /// <summary>
    /// Gets or sets the email address of the charity.
    /// </summary>
    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the password for the charity account.
    /// </summary>
    [Required]
    [RegularExpression(@"^.{6,}$", ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets the confirmation password to verify the password.
    /// </summary>
    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; }

    /// <summary>
    /// Gets or sets the phone number of the charity.
    /// </summary>
    [Required]
    [RegularExpression(@"^\+?[0-9]{7,15}$", ErrorMessage = "Invalid phone number.")]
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
    [Required]
    public string RegistrationNumber { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the charity has accepted the terms and conditions.
    /// </summary>
    [Required]
    public bool HasAcceptedTerms { get; set; } = false;
}
