using Core.Entities;

namespace Core.Interfaces;

public interface INotificationService
{
    Task AddNotificationAsync(string userId, string message, string? charityName = null);
    Task<List<Notification>> GetUserNotificationsAsync(string userId);
    Task<bool> MarkNotificationAsReadAsync(int notificationId);
    Task MarkAllNotificationsAsReadAsync(string userId);
    Task<bool> DeleteNotificationAsync(int notificationId, string userId);
    Task<bool> DeleteReadNotificationsAsync(string userId);
    Task<List<Notification>> GetUserNotificationsHistory(string userId);
    Task<bool> DeleteAllNotificationsAsync(string userId);
}