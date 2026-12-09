using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RedisConnectionManager : IRedisConnectionManager
{
    private const string ConnectedUsersKey = "connected:users";
    private readonly IDatabase _database;
    private readonly ILogger<RedisConnectionManager> _logger;

    public RedisConnectionManager(IConnectionMultiplexer redis, ILogger<RedisConnectionManager> logger)
    {
        _database = redis.GetDatabase(1);
        _logger = logger;
    }

    public async Task<bool> AddConnectedUserAsync(string userId)
    {
        return await _database.SetAddAsync(ConnectedUsersKey, userId);
    }

    public async Task<bool> RemoveConnectedUserAsync(string userId)
    {
        return await _database.SetRemoveAsync(ConnectedUsersKey, userId);
    }

    public async Task<bool> IsUserConnectedAsync(string userId)
    {
        return await _database.SetContainsAsync(ConnectedUsersKey, userId);
    }
}