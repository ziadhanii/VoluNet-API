using Core.Entities;
using Microsoft.AspNetCore.Authorization;

using Core.Entities;
using Microsoft.AspNetCore.Authorization;
namespace API.Hubs;

[Authorize]
public class NotificationHub(INotificationService notificationService) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier;
        if (userId != null)
        {
            await SendPendingNotificationsAsync(userId);
        }

        await base.OnConnectedAsync();
    }

    private const int PendingPageSize = 20;

    private async Task SendPendingNotificationsAsync(string userId)
    {
        var page = await notificationService.GetUserNotificationsAsync(userId, 1, PendingPageSize);
        if (page.IsFailure)
            return;

        foreach (var notification in page.Value!.Items)
        {
            try
            {
                await Clients.User(userId).SendAsync("ReceiveNotification", notification);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send notification {notification.Id} to user {userId}: {ex.Message}");
            }
        }
    }
}
