using Infrastructure.Services.External_Services.SignalR;
using Microsoft.AspNetCore.SignalR;


namespace Infrastructure.Services.Internal_Services;

public class NotificationService(VoluNetContext context, IHubContext<NotificationHub> hubContext)
    : INotificationService
{
    public async Task AddNotificationAsync(string userId, string message, string? charityName = null)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(message))
            return;

        var notification = new Notification
        {
            UserId = userId,
            Message = message,
            CharityName = charityName,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await context.Notifications.AddAsync(notification);
        await context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(charityName))
        {
            await hubContext.Clients.User(userId).SendAsync("ReceiveNotification", new
            {
                message = message,
                charityName = charityName
            });
        }
        else
        {
            await hubContext.Clients.User(userId).SendAsync("ReceiveNotification", new
            {
                message = message
            });
        }
    }

    public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return new List<Notification>();

        var notifications = await context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        await hubContext.Clients.User(userId).SendAsync("UpdateNotifications", notifications);
        return notifications;
    }

    public async Task<List<Notification>> GetUserNotificationsHistory(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return new List<Notification>();

        var notifications = await context.Notifications
            .Where(n => n.UserId == userId && n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        await hubContext.Clients.User(userId).SendAsync("UpdateNotificationsHistory", notifications);
        return notifications;
    }

    public async Task<bool> MarkNotificationAsReadAsync(int notificationId)
    {
        var notification = await context.Notifications.FindAsync(notificationId);
        if (notification == null)
            return false;

        notification.IsRead = true;
        await context.SaveChangesAsync();

        await hubContext.Clients.User(notification.UserId).SendAsync("NotificationRead", notificationId);
        return true;
    }

    public async Task MarkAllNotificationsAsReadAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return;

        var notifications = await context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        notifications.ForEach(n => n.IsRead = true);
        await context.SaveChangesAsync();

        await hubContext.Clients.User(userId).SendAsync("AllNotificationsRead");
    }

    public async Task<bool> DeleteNotificationAsync(int notificationId, string userId)
    {
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification == null)
            return false;

        context.Notifications.Remove(notification);
        await context.SaveChangesAsync();

        await hubContext.Clients.User(userId).SendAsync("NotificationDeleted", notificationId);
        return true;
    }

    public async Task<bool> DeleteReadNotificationsAsync(string userId)
    {
        var readNotifications = await context.Notifications
            .Where(n => n.IsRead && n.UserId == userId)
            .ToListAsync();

        if (readNotifications.Count == 0)
            return false;

        context.Notifications.RemoveRange(readNotifications);
        await context.SaveChangesAsync();

        await hubContext.Clients.User(userId).SendAsync("ReadNotificationsDeleted");
        return true;
    }

    public async Task<bool> DeleteAllNotificationsAsync(string userId)
    {
        var notifications = await context.Notifications
            .Where(n => n.UserId == userId)
            .ToListAsync();

        if (notifications == null || notifications.Count == 0)
            return false;

        context.Notifications.RemoveRange(notifications);
        var result = await context.SaveChangesAsync();
        await hubContext.Clients.User(userId).SendAsync("AllNotificationsDeleted");
        return result > 0;
    }
}