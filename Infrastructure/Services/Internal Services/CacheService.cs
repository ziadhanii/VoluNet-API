using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services.Internal_Services;

public class CacheService : ICacheService
{
    private readonly IDatabase _database;
    private readonly ILogger<CacheService> _logger;

    public CacheService(IConnectionMultiplexer redis, ILogger<CacheService> logger)
    {
        _database = redis.GetDatabase(1);
        _logger = logger;
    }

    public async Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive)
    {
        try
        {
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var serializedResponse = JsonSerializer.Serialize(response, options);

            _logger.LogInformation("Caching response for key: {CacheKey} with TTL: {TimeToLiveSeconds} seconds",
                cacheKey, timeToLive.TotalSeconds);

            var success = await _database.StringSetAsync(cacheKey, serializedResponse, timeToLive);

            if (success)
            {
                _logger.LogInformation("Successfully cached response for key: {CacheKey}", cacheKey);
            }
            else
            {
                _logger.LogWarning("Failed to cache response for key: {CacheKey}", cacheKey);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while caching response for key: {CacheKey}", cacheKey);
            throw; // إعادة رمي الاستثناء بعد تسجيله
        }
    }

    public async Task<string?> GetCachedResponseAsync(string cacheKey)
    {
        try
        {
            _logger.LogInformation("Retrieving cached response for key: {CacheKey}", cacheKey);

            var cachedResponse = await _database.StringGetAsync(cacheKey);

            if (cachedResponse.IsNullOrEmpty)
            {
                _logger.LogInformation("No cached response found for key: {CacheKey}", cacheKey);
                return null;
            }

            _logger.LogInformation("Successfully retrieved cached response for key: {CacheKey}", cacheKey);
            return cachedResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving cached response for key: {CacheKey}",
                cacheKey);
            throw; // إعادة رمي الاستثناء بعد تسجيله
        }
    }

    public async Task RemoveCacheByPattern(string pattern)
    {
        try
        {
            _logger.LogInformation("Removing cache entries with pattern: {Pattern}", pattern);

            var server = _database.Multiplexer.GetServer(_database.Multiplexer.GetEndPoints().First());
            var keys = server.Keys(database: 1, pattern: $"*{pattern}*").ToArray();

            if (keys.Length > 0)
            {
                var success = await _database.KeyDeleteAsync(keys);

                if (success != 0)
                {
                    _logger.LogInformation("Successfully removed cache entries with pattern: {Pattern}", pattern);
                }
                else
                {
                    _logger.LogWarning("No cache entries found for pattern: {Pattern}", pattern);
                }
            }
            else
            {
                _logger.LogWarning("No keys found for pattern: {Pattern}", pattern);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while removing cache entries with pattern: {Pattern}", pattern);
            throw; // إعادة رمي الاستثناء بعد تسجيله
        }
    }
}