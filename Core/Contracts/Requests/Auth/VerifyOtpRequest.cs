

namespace Core.Contracts.Requests.Auth;

public record VerifyOtpRequest
{
    public string Email { get; set; }

    public string Otp { get; set; }
}