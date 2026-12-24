
namespace Infrastructure.Services;

public class OtpService(
    IOtpStore store,
    IOptions<OtpSettings> otpSettings,
    ILogger<OtpService> logger) : IOTPService
{
    private readonly OtpSettings _otpSettings = otpSettings.Value;

    public async Task<Result<string>> GenerateOtpAsync(string email)
    {
        var otp = GenerateRandomOtp();
        var expirationTime = TimeSpan.FromMinutes(_otpSettings.OtpValidityDurationMinutes);

        try
        {
            await store.SetAsync(email, otp, expirationTime);
            logger.LogInformation("OTP generated and stored successfully for email: {Email}", email);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to store OTP for email: {Email}", email);
            return Result.Failure<string>(OtpErrors.StoreUnavailable);
        }

        return Result.Success(otp);
    }

    public async Task<Result> VerifyOtpAsync(string email, string otp)
    {
        try
        {
            var storedOtp = await store.GetAsync(email);
            if (storedOtp is null || storedOtp != otp)
            {
                logger.LogWarning("OTP verification failed for email: {Email}", email);
                return Result.Failure(AuthErrors.InvalidOtp);
            }

            await store.RemoveAsync(email);
            logger.LogInformation("OTP verified successfully for email: {Email}", email);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to verify OTP for email: {Email}", email);
            return Result.Failure(OtpErrors.StoreUnavailable);
        }
    }

    private static string GenerateRandomOtp()
    {
        using var rng = RandomNumberGenerator.Create();
        var buffer = new byte[4];
        rng.GetBytes(buffer);
        var otp = BitConverter.ToUInt32(buffer, 0) % 1000000;
        return otp.ToString("D6");
    }
}