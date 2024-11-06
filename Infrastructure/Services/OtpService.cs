using Core.Interfaces;
using StackExchange.Redis;
using System.Security.Cryptography;
using Core.Configurations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class OtpService : IOTPService
{
    private readonly IDatabase _database;
    private readonly OtpSettings _otpSettings;

    public OtpService(IOptions<RedisSettings> redisSettings, IOptions<OtpSettings> otpSettings)
    {
        _database = ConnectionMultiplexer.Connect(redisSettings.Value.ConnectionString).GetDatabase();
        _otpSettings = otpSettings.Value;
    }

    public async Task<string> GenerateOtpAsync(string email)
    {
        var otp = GenerateRandomOtp();
        var expirationTime = TimeSpan.FromMinutes(_otpSettings.OtpValidityDurationMinutes);
        await _database.StringSetAsync(email, otp, expirationTime);
        return otp;
    }

    public async Task<bool> VerifyOtpAsync(string email, string otp)
    {
        var storedOtp = await _database.StringGetAsync(email);
        if (storedOtp.IsNull)
        {
            return false;
        }

        if (storedOtp != otp)
        {
            return false;
        }

        await _database.KeyDeleteAsync(email);
        return true;
    }

    private static string GenerateRandomOtp()
    {
        using var rng = new RNGCryptoServiceProvider();
        var buffer = new byte[4];
        rng.GetBytes(buffer);
        var otp = BitConverter.ToUInt32(buffer, 0) % 1000000;
        return otp.ToString("D6");
    }
}