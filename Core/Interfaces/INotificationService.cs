using Core.Contracts.Requests.Notification;

using Core.Contracts.Requests.Notification;
namespace Core.Interfaces;

public interface INotificationService
{
    Task<NotificationResponse> AddNotificationAsync(Notification notification);
    Task<PaginatedList<NotificationResponse>> GetUserNotificationsAsync(string userId, int page, int pageSize);
    Task<PaginatedList<NotificationResponse>> GetUserNotificationsHistoryAsync(string userId, int page, int pageSize);
    Task<bool> MarkNotificationAsReadAsync(int notificationId, string userId);
    Task MarkAllNotificationsAsReadAsync(string userId);
    Task<bool> DeleteNotificationAsync(int notificationId, string userId);
    Task<bool> DeleteReadNotificationsAsync(string userId);
    Task<bool> DeleteAllNotificationsAsync(string userId);
}