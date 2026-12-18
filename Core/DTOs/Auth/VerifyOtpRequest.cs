// filepath: d:\Projects\.Net\Taw3ny\API\DTOs\Auth\VerifyOtpRequest.cs
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Auth;

public record VerifyOtpRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Otp { get; set; }
}