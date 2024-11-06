using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

/// <summary>
/// Data transfer object for changing a user's password.
/// </summary>
public class ChangePasswordDto
{
    /// <summary>
    /// Gets or sets the current password of the user.
    /// </summary>
    [Required]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; }

    /// <summary>
    /// Gets or sets the new password that the user wants to set.
    /// </summary>
    [Required(ErrorMessage = "New password is required.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; }

    /// <summary>
    /// Gets or sets the confirmation of the new password.
    /// </summary>
    [Required(ErrorMessage = "Please confirm your new password.")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
}