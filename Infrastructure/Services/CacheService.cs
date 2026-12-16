using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services.Internal_Services;

public class CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger) : ICacheService
{
    public Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive)
    {
        try
        {
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var serializedResponse = JsonSerializer.Serialize(response, options);

            memoryCache.Set(cacheKey, serializedResponse, timeToLive);
            logger.LogInformation("Successfully cached response for key: {CacheKey}", cacheKey);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while caching response for key: {CacheKey}", cacheKey);
        }

        return Task.CompletedTask;
    }

    public Task<string?> GetCachedResponseAsync(string cacheKey)
    {
        try
        {
            if (memoryCache.TryGetValue(cacheKey, out string? cachedResponse))
            {
                logger.LogInformation("Successfully retrieved cached response for key: {CacheKey}", cacheKey);
                return Task.FromResult(cachedResponse);
            }

            return Task.FromResult<string?>(null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving cached response for key: {CacheKey}", cacheKey);
            return Task.FromResult<string?>(null);
        }
    }

    public Task RemoveCacheByPattern(string pattern)
    {
        logger.LogInformation("RemoveCacheByPattern called for pattern: {Pattern}", pattern);
        return Task.CompletedTask;
    }
}
