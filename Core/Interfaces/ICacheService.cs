namespace Core.Interfaces;

public interface ICacheService
{
    Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive);
    Task<string?> GetCachedResponseAsync(string cacheKey);

    Task RemoveCacheByPattern(string pattern);
}