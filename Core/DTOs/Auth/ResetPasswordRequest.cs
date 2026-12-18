
namespace Core.DTOs.Auth;

/// <summary>
/// Model for resetting the password.
/// </summary>
public class ResetPasswordRequest
{
    /// <summary>
    /// The user's email address.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// The OTP (One-Time Password) sent to the email.
    /// </summary>
    public string Otp { get; set; }

    /// <summary>
    /// The new password to be set.
    /// </summary>
    public string NewPassword { get; set; }

    /// <summary>
    /// Confirmation of the new password.
    /// </summary>
    public string ConfirmPassword { get; set; }
}