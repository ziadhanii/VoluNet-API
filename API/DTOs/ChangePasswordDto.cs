using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.DTOs;

public class ChangePasswordDto
{
    [Required] public string CurrentPassword { get; set; }

    [Required]
    [RegularExpression(@"^.{6,}$", ErrorMessage = "Password must be at least 6 characters long.")]
    public string NewPassword { get; set; }

    [Required]
    [NotMapped]
    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    public string ConfirmNewPassword { get; set; }
}