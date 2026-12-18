namespace Core.Interfaces;

/// <summary>
/// Caches a serialized response under a key built by CacheKeys, and removes
/// entries by resource so a change cannot leave a stale copy behind.
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string cacheKey);

    Task SetAsync<T>(string cacheKey, T value, TimeSpan timeToLive);

    Task RemoveAsync(string cacheKey);

    Task RemoveByPrefixAsync(string prefix);
}
