using Microsoft.AspNetCore.SignalR;


namespace Infrastructure.Services.External_Services.SignalR;

public class NotificationHub : Hub
{
    public async Task SendNotification(string userId, string message, string charityName = null)
    {
        await Clients.User(userId).SendAsync("ReceiveNotification", message, charityName);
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