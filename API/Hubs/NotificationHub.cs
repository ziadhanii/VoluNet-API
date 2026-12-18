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

    private async Task SendPendingNotificationsAsync(string userId)
    {
        var notifications = await notificationService.GetUserNotificationsAsync(userId);
        var unreadNotifications = notifications.Where(n => !n.IsRead).ToList();

        foreach (var notification in unreadNotifications)
        {
            try
            {
                await Clients.User(userId).SendAsync("ReceiveNotification", notification);
                
                await notificationService.MarkNotificationAsReadAsync(notification.Id, userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send notification {notification.Id} to user {userId}: {ex.Message}");
            }
        }
    }
}
