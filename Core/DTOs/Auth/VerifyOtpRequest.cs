
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Auth;

public record VerifyOtpRequest
{
    public string Email { get; set; }

    public string Otp { get; set; }
}