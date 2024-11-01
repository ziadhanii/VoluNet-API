using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class RegisterCharityDto
{
    
    [Required]
    [StringLength(100, ErrorMessage = "Charity name can't be longer than 100 characters.")]
    public string CharityName { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }

    [Required]
    [RegularExpression(@"^.{6,}$", ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; }

    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; }

    [Required]
    [RegularExpression(@"^\+?[0-9]{7,15}$", ErrorMessage = "Invalid phone number.")]
    public string PhoneNumber { get; set; }

    public string? FacebookLink { get; set; }
    public string? InstagramLink { get; set; }
    public string? WebsiteUrl { get; set; }

    [Required] public string RegistrationNumber { get; set; }

    [Required] public bool HasAcceptedTerms { get; set; } = false;
}