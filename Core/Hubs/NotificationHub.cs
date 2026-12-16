using System.Security.Claims;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Core.Hubs;

[Authorize]
public class NotificationHub(
    ICacheService cacheService,
    INotificationService notificationService)
    : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId != null)
        {
            await cacheService.CacheResponseAsync(userId, true, TimeSpan.FromMinutes(1));
            // await userConnectionService.AddConnectedUserAsync(userId, Context.ConnectionId);
            await SendPendingNotificationsAsync(userId);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId != null)
        {
            // await userConnectionService.RemoveConnectedUserAsync(userId, Context.ConnectionId);
        }
        await base.OnDisconnectedAsync(exception);
    }

    private async Task SendPendingNotificationsAsync(string userId)
    {
        try
        {
            var allNotifications = await notificationService.GetUserNotificationsAsync(userId);
            var unreadNotifications = allNotifications.Where(n => !n.IsRead).ToList();

            foreach (var notification in unreadNotifications)
            {
                try
                {
                    await Clients.User(userId).SendAsync("ReceiveNotification", notification);
                    // Only mark as read after successful delivery
                    await notificationService.MarkNotificationAsReadAsync(notification.Id);
                }
                catch (Exception ex)
                {
                    // Log the error but continue with other notifications
                    // You might want to add proper logging here
                    Console.WriteLine($"Failed to send notification {notification.Id} to user {userId}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            // Log the error
            Console.WriteLine($"Error in SendPendingNotificationsAsync for user {userId}: {ex.Message}");
        }
    }

    public async Task UpdateNotifications(string userId, List<Notification> notifications)
    {
        await Clients.User(userId).SendAsync("UpdateNotifications", notifications);
    }

    public async Task UpdateNotificationsHistory(string userId, List<Notification> notifications)
    {
        await Clients.User(userId).SendAsync("UpdateNotificationsHistory", notifications);
    }

    public async Task NotificationRead(string userId, int notificationId)
    {
        await Clients.User(userId).SendAsync("NotificationRead", notificationId);
    }

    public async Task AllNotificationsRead(string userId)
    {
        await Clients.User(userId).SendAsync("AllNotificationsRead");
    }

    public async Task NotificationDeleted(string userId, int notificationId)
    {
        await Clients.User(userId).SendAsync("NotificationDeleted", notificationId);
    }

    public async Task ReadNotificationsDeleted(string userId)
    {
        await Clients.User(userId).SendAsync("ReadNotificationsDeleted");
    }

    public async Task AllNotificationsDeleted(string userId)
    {
        await Clients.User(userId).SendAsync("AllNotificationsDeleted");
    }
}