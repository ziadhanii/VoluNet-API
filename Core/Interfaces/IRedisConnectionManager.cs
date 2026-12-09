namespace Core.Interfaces;

public interface IRedisConnectionManager
{
    Task<bool> AddConnectedUserAsync(string userId);
    Task<bool> RemoveConnectedUserAsync(string userId);
    Task<bool> IsUserConnectedAsync(string userId);
}