using Infrastructure.Services.External_Services.SignalR;
using Microsoft.AspNetCore.SignalR;


namespace Infrastructure.Services.Internal_Services;

public class NotificationService(
    VoluNetContext context,
    IHubContext<NotificationHub> hubContext,
    IEmailService emailService)
    : INotificationService
{
    private Notification? _currentNotification;

    public async Task AddNotificationAsync(string userId, string message, string? senderName = null)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(message))
            return;

        _currentNotification = new Notification
        {
            ReceiverId = userId,
            Message = message,
            SenderName = senderName,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await context.Notifications.AddAsync(_currentNotification);
        await context.SaveChangesAsync();

        await SendEmailNotification(userId, message, senderName); 
        await SendRealTimeNotification(userId, message, senderName); 
    }

    private async Task SendEmailNotification(string userId, string message, string? charityName)
    {
        if (_currentNotification == null) return;

        var user = await context.Users.FindAsync(userId);
        if (user == null || string.IsNullOrWhiteSpace(user.Email)) return;

        var subject = charityName != null 
            ? $"New notification from {charityName}" 
            : "New notification";

        await emailService.SendEmailAsync(user.Email, subject, message);
    }
    
    private async Task SendRealTimeNotification(string userId, string message, string? charityName)
    {
        if (_currentNotification == null) return;

        var notificationMessage = new Notification()
        {
            SenderId = _currentNotification.SenderId,
            SenderName = _currentNotification.SenderName,
            SenderPictureUrl = _currentNotification.SenderPictureUrl,
            ReceiverId = _currentNotification.ReceiverId,
            ReceiverName = _currentNotification.ReceiverName,
            Title = _currentNotification.Title,
            Message = _currentNotification.Message,
            IsRead = _currentNotification.IsRead,
            CreatedAt = _currentNotification.CreatedAt
        };

        await hubContext.Clients.User(userId).SendAsync("ReceiveNotification", notificationMessage);
    }

    public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return new List<Notification>();

        var notifications = await context.Notifications
            .Where(n => n.ReceiverId == userId && !n.IsRead)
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
            .Where(n => n.ReceiverId == userId && n.IsRead)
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

        await hubContext.Clients.User(notification.ReceiverId).SendAsync("NotificationRead", notificationId);
        return true;
    }

    public async Task MarkAllNotificationsAsReadAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return;

        var notifications = await context.Notifications
            .Where(n => n.ReceiverId == userId && !n.IsRead)
            .ToListAsync();

        notifications.ForEach(n => n.IsRead = true);
        await context.SaveChangesAsync();

        await hubContext.Clients.User(userId).SendAsync("AllNotificationsRead");
    }

    public async Task<bool> DeleteNotificationAsync(int notificationId, string userId)
    {
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.ReceiverId == userId);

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
            .Where(n => n.IsRead && n.ReceiverId == userId)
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
            .Where(n => n.ReceiverId == userId)
            .ToListAsync();

        if (notifications == null || notifications.Count == 0)
            return false;

        context.Notifications.RemoveRange(notifications);
        var result = await context.SaveChangesAsync();
        await hubContext.Clients.User(userId).SendAsync("AllNotificationsDeleted");
        return result > 0;
    }
}