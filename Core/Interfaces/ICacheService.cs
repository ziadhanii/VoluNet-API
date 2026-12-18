namespace Core.Interfaces;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string cacheKey);

    Task SetAsync<T>(string cacheKey, T value, TimeSpan timeToLive);

    Task RemoveAsync(string cacheKey);

    Task RemoveByPrefixAsync(string prefix);
}
