namespace Core.Interfaces;

public interface IOTPService
{
    Task<string> GenerateOtpAsync(string email);
    Task<bool> VerifyOtpAsync(string email, string otp);
}