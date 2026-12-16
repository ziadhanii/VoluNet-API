namespace Core.Interfaces;

public interface IRealTimeNotifier
{
    Task SendToUserAsync(string userId, string method, object? arg = null, CancellationToken cancellationToken = default);
}
