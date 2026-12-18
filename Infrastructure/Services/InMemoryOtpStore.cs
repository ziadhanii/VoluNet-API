using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Services;

public class InMemoryOtpStore(IMemoryCache cache) : IOtpStore
{
    public Task SetAsync(string key, string value, TimeSpan lifetime)
    {
        cache.Set(key, value, lifetime);
        return Task.CompletedTask;
    }

    public Task<string?> GetAsync(string key)
        => Task.FromResult(cache.TryGetValue(key, out string? value) ? value : null);

    public Task RemoveAsync(string key)
    {
        cache.Remove(key);
        return Task.CompletedTask;
    }
}
