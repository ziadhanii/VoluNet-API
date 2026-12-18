using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

public class AttendanceQrService(IConfiguration configuration) : IAttendanceQrService
{
    private const int WindowSeconds = 60;

    private readonly string _secret = configuration["Attendance:QrSecret"]
                                      ?? configuration["JWT:Key"]
                                      ?? throw new InvalidOperationException(
                                          "Attendance:QrSecret or JWT:Key must be configured.");

    public string CreatePayload(int opportunityId)
    {
        var window = CurrentWindow();
        return $"{opportunityId}:{window}:{Sign(opportunityId, window)}";
    }

    public bool TryReadPayload(string payload, out int opportunityId)
    {
        opportunityId = 0;

        var parts = payload.Split(':');
        if (parts.Length != 3 || !int.TryParse(parts[0], out opportunityId) ||
            !long.TryParse(parts[1], out var window))
            return false;

        var currentWindow = CurrentWindow();

        // The current window and the one before it, so a code scanned just as it
        // rotates still works, and anything older does not.
        if (window != currentWindow && window != currentWindow - 1)
            return false;

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Sign(opportunityId, window)),
            Encoding.UTF8.GetBytes(parts[2]));
    }

    private static long CurrentWindow() => DateTimeOffset.UtcNow.ToUnixTimeSeconds() / WindowSeconds;

    private string Sign(int opportunityId, long window)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{opportunityId}:{window}"));
        return Convert.ToHexString(hash)[..16];
    }
}
