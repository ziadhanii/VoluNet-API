namespace Core.Interfaces;

public interface IOtpStore
{
    Task SetAsync(string key, string value, TimeSpan lifetime);
    Task<string?> GetAsync(string key);
    Task RemoveAsync(string key);
}
