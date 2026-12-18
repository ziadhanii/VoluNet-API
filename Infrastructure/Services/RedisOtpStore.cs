namespace Infrastructure.Services;

public class RedisOtpStore(IConnectionMultiplexer connection) : IOtpStore
{
    public Task SetAsync(string key, string value, TimeSpan lifetime)
        => connection.GetDatabase().StringSetAsync(key, value, lifetime);

    public async Task<string?> GetAsync(string key)
    {
        var value = await connection.GetDatabase().StringGetAsync(key);
        return value.IsNullOrEmpty ? null : value.ToString();
    }

    public Task RemoveAsync(string key)
        => connection.GetDatabase().KeyDeleteAsync(key);
}
