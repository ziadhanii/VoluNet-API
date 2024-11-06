using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

/// <summary>
/// Represents a request to reset a user's password.
/// </summary>
public class ResetPasswordRequest
{
    /// <summary>
    /// Gets or sets the email address of the user requesting the password reset.
    /// </summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the new password for the user.
    /// </summary>
    [Required(ErrorMessage = "New password is required.")]
    [StringLength(100, ErrorMessage = "New password must be at least 6 characters long and a maximum of 100 characters.", MinimumLength = 6)]
    public string NewPassword { get; set; }
}