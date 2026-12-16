// filepath: d:\Projects\.Net\Taw3ny\API\DTOs\Auth\VerifyOtpDto.cs
using System.ComponentModel.DataAnnotations;

namespace API.DTOs.Auth;

public record VerifyOtpDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Otp { get; set; }
}