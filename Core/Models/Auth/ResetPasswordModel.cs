using System.ComponentModel.DataAnnotations;

namespace Core.Models.Auth;

/// <summary>
/// Model for resetting the password.
/// </summary>
public class ResetPasswordModel
{
    /// <summary>
    /// The user's email address.
    /// </summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; }

    /// <summary>
    /// The OTP (One-Time Password) sent to the email.
    /// </summary>
    [Required(ErrorMessage = "OTP is required.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be exactly 6 digits.")]
    public string Otp { get; set; }

    /// <summary>
    /// The new password to be set.
    /// </summary>
    [Required(ErrorMessage = "New password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string NewPassword { get; set; }

    /// <summary>
    /// Confirmation of the new password.
    /// </summary>
    [Required(ErrorMessage = "Password confirmation is required.")]
    [Compare("NewPassword", ErrorMessage = "The password and confirmation do not match.")]
    public string ConfirmPassword { get; set; }
}