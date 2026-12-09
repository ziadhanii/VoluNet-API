// filepath: d:\Projects\.Net\VoluNet\API\DTOs\Auth\VerifyOtpDto.cs
using System.ComponentModel.DataAnnotations;

namespace API.DTOs.Auth;

public class VerifyOtpDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Otp { get; set; }
}