namespace Core.DTOs.Auth;

/// <summary>
/// Data transfer object for changing a user's password.
/// </summary>
public record ChangePasswordRequest
{
    /// <summary>
    /// Gets or sets the current password of the user.
    /// </summary>
    public string CurrentPassword { get; set; }

    /// <summary>
    /// Gets or sets the new password that the user wants to set.
    /// </summary>
    public string NewPassword { get; set; }

    /// <summary>
    /// Gets or sets the confirmation of the new password.
    /// </summary>
    public string ConfirmPassword { get; set; }
}