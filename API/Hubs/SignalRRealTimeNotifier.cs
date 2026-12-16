using Core.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs;

public class SignalRRealTimeNotifier(IHubContext<NotificationHub> hubContext) : IRealTimeNotifier
{
    public async Task SendToUserAsync(
        string userId,
        string method,
        object? arg = null,
        CancellationToken cancellationToken = default)
    {
        if (arg is null)
            await hubContext.Clients.User(userId).SendAsync(method, cancellationToken);
        else
            await hubContext.Clients.User(userId).SendAsync(method, arg, cancellationToken);
    }
}
