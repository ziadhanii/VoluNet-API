namespace Core.Interfaces;

public interface IOTPService
{
    Task<Result<string>> GenerateOtpAsync(string email);
    Task<Result> VerifyOtpAsync(string email, string otp);
}