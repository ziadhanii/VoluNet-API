using Core.Contracts.Requests.Notification;

using Core.Contracts.Requests.Notification;
namespace Core.Interfaces;

public interface INotificationService
{
    Task<NotificationResponse> AddNotificationAsync(Notification notification);
    Task<Result<PaginatedList<NotificationResponse>>> GetUserNotificationsAsync(string? userId, int page,
        int pageSize);
    Task<Result<PaginatedList<NotificationResponse>>> GetUserNotificationsHistoryAsync(string? userId, int page,
        int pageSize);
    Task<Result> MarkNotificationAsReadAsync(int notificationId, string? userId);
    Task<Result> MarkAllNotificationsAsReadAsync(string? userId);
    Task<Result> DeleteNotificationAsync(int notificationId, string? userId);
    Task<Result> DeleteReadNotificationsAsync(string? userId);
    Task<Result> DeleteAllNotificationsAsync(string? userId);
}