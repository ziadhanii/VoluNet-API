using Core.DTOs.Notification;

using Core.DTOs.Notification;
namespace Core.Interfaces;

public interface INotificationService
{
    Task<Notification> AddNotificationAsync(Notification notification);
    Task<List<NotificationResponse>> GetUserNotificationsAsync(string userId);
    Task<List<NotificationResponse>> GetUserNotificationsHistory(string userId);
    Task<bool> MarkNotificationAsReadAsync(int notificationId, string userId);
    Task MarkAllNotificationsAsReadAsync(string userId);
    Task<bool> DeleteNotificationAsync(int notificationId, string userId);
    Task<bool> DeleteReadNotificationsAsync(string userId);
    Task<bool> DeleteAllNotificationsAsync(string userId);
}