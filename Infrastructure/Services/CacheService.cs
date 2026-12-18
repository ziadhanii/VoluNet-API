using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger) : ICacheService
{
    // IMemoryCache cannot enumerate its keys, so the keys that were written are
    // tracked here. That is what makes removing a whole resource exact.
    private static readonly ConcurrentDictionary<string, byte> Keys = new();

    private static readonly JsonSerializerOptions SerializerOptions =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public Task<T?> GetAsync<T>(string cacheKey)
    {
        if (!memoryCache.TryGetValue(cacheKey, out string? serialized) || serialized is null)
            return Task.FromResult<T?>(default);

        try
        {
            return Task.FromResult(JsonSerializer.Deserialize<T>(serialized, SerializerOptions));
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Cached value for {CacheKey} could not be read and will be dropped.", cacheKey);
            memoryCache.Remove(cacheKey);
            Keys.TryRemove(cacheKey, out _);
            return Task.FromResult<T?>(default);
        }
    }

    public Task SetAsync<T>(string cacheKey, T value, TimeSpan timeToLive)
    {
        var serialized = JsonSerializer.Serialize(value, SerializerOptions);
        memoryCache.Set(cacheKey, serialized, timeToLive);
        Keys[cacheKey] = 0;

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string cacheKey)
    {
        memoryCache.Remove(cacheKey);
        Keys.TryRemove(cacheKey, out _);

        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix)
    {
        var removed = 0;

        foreach (var key in Keys.Keys)
        {
            if (!key.StartsWith(prefix, StringComparison.Ordinal))
                continue;

            memoryCache.Remove(key);
            Keys.TryRemove(key, out _);
            removed++;
        }

        logger.LogInformation("Invalidated {Count} cache entries under {Prefix}.", removed, prefix);

        return Task.CompletedTask;
    }
}
