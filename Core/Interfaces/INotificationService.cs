using Core.Entities;

namespace Core.Interfaces;

public interface INotificationService
{
    Task<Notification> AddNotificationAsync(Notification notification);
    Task<List<Notification>> GetUserNotificationsAsync(string userId);
    Task<List<Notification>> GetUserNotificationsHistory(string userId);
    Task<bool> MarkNotificationAsReadAsync(int notificationId, string userId);
    Task MarkAllNotificationsAsReadAsync(string userId);
    Task<bool> DeleteNotificationAsync(int notificationId, string userId);
    Task<bool> DeleteReadNotificationsAsync(string userId);
    Task<bool> DeleteAllNotificationsAsync(string userId);
    Task UpdateNotificationsAsync(string userId, List<Notification> notifications);
    Task UpdateNotificationsHistoryAsync(string userId, List<Notification> notifications);
}