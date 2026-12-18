using Core.Errors;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class OtpService : IOTPService
{
    private readonly IDatabase _database;
    private readonly OtpSettings _otpSettings;
    private readonly ILogger<OtpService> _logger;

    public OtpService(IConnectionMultiplexer connectionMultiplexer, IOptions<OtpSettings> otpSettings,
        ILogger<OtpService> logger)
    {
        _database = connectionMultiplexer.GetDatabase();
        _otpSettings = otpSettings.Value;
        _logger = logger;
    }

    public async Task<Result<string>> GenerateOtpAsync(string email)
    {
        var otp = GenerateRandomOtp();
        var expirationTime = TimeSpan.FromMinutes(_otpSettings.OtpValidityDurationMinutes);

        try
        {
            await _database.StringSetAsync(email, otp, expirationTime);
            _logger.LogInformation("OTP generated and stored successfully for email: {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to store OTP for email: {Email}", email);
            return Result.Failure<string>(OtpErrors.StoreUnavailable);
        }

        return Result.Success(otp);
    }

    public async Task<Result> VerifyOtpAsync(string email, string otp)
    {
        try
        {
            var storedOtp = await _database.StringGetAsync(email);
            if (storedOtp.IsNullOrEmpty || storedOtp != otp)
            {
                _logger.LogWarning("OTP verification failed for email: {Email}", email);
                return Result.Failure(AuthErrors.InvalidOtp);
            }

            await _database.KeyDeleteAsync(email);
            _logger.LogInformation("OTP verified successfully for email: {Email}", email);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify OTP for email: {Email}", email);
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