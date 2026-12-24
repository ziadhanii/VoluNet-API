
namespace Infrastructure.Services;

public class NotificationService(
    IUnitOfWork unitOfWork,
    IRealTimeNotifier realTimeNotifier,
    UserManager<AppUser> userManager,
    IMapper mapper)
    : INotificationService
{
    private async Task EnrichNotificationAsync(Notification notification)
    {
        if (string.IsNullOrEmpty(notification.SenderId) || string.IsNullOrEmpty(notification.ReceiverId))
            return;

        var senderUser = await userManager.FindByIdAsync(notification.SenderId);
        var receiverUser = await userManager.FindByIdAsync(notification.ReceiverId);

        if (senderUser != null)
        {
            notification.SenderName = senderUser.FullName;
            notification.SenderPictureUrl = senderUser.PictureUrl;
        }

        if (receiverUser != null)
        {
            notification.ReceiverName = receiverUser.FullName;
        }
    }


    public async Task<NotificationResponse> AddNotificationAsync(Notification notification)
    {
        await EnrichNotificationAsync(notification);

        if (string.IsNullOrEmpty(notification.ReceiverId))
            return mapper.Map<NotificationResponse>(notification);

        
        
        
        
        
        
        

        await unitOfWork.Repository<Notification>().AddAsync(notification);
        await unitOfWork.CompleteAsync();

        if (!string.IsNullOrEmpty(notification.ReceiverId))
        {
            try
            {
                await realTimeNotifier.SendToUserAsync(notification.ReceiverId, "ReceiveNotification",
                    mapper.Map<NotificationResponse>(notification));
            }
            catch
            {
                
            }
        }


        return mapper.Map<NotificationResponse>(notification);
    }

    public async Task<Result<PaginatedList<NotificationResponse>>> GetUserNotificationsAsync(string? userId, int page,
        int pageSize)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<PaginatedList<NotificationResponse>>(AuthErrors.Unauthorized);

        var criteria = UnreadFor(userId);

        var repository = unitOfWork.Repository<Notification>();
        var unread = await repository.GetAllWithSpecAsync(new NotificationSpecification(criteria, page, pageSize));
        var total = await repository.GetCountWithSpecAsync(new NotificationSpecification(criteria));

        var notifications = unread.Select(notification => mapper.Map<NotificationResponse>(notification)).ToList();

        await realTimeNotifier.SendToUserAsync(userId, "UpdateNotifications", notifications);

        return Result.Success(new PaginatedList<NotificationResponse>(notifications, page, total, pageSize));
    }

    public async Task<Result<PaginatedList<NotificationResponse>>> GetUserNotificationsHistoryAsync(string? userId,
        int page, int pageSize)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<PaginatedList<NotificationResponse>>(AuthErrors.Unauthorized);

        var criteria = ReadFor(userId);

        var repository = unitOfWork.Repository<Notification>();
        var read = await repository.GetAllWithSpecAsync(new NotificationSpecification(criteria, page, pageSize));
        var total = await repository.GetCountWithSpecAsync(new NotificationSpecification(criteria));

        var notifications = read.Select(notification => mapper.Map<NotificationResponse>(notification)).ToList();

        await realTimeNotifier.SendToUserAsync(userId, "UpdateNotificationsHistory", notifications);

        return Result.Success(new PaginatedList<NotificationResponse>(notifications, page, total, pageSize));
    }

    private static Expression<Func<Notification, bool>>? UnreadFor(string userId)
        => string.IsNullOrEmpty(userId) ? null : n => n.ReceiverId == userId && !n.IsRead;

    private static Expression<Func<Notification, bool>>? ReadFor(string userId)
        => string.IsNullOrEmpty(userId) ? null : n => n.ReceiverId == userId && n.IsRead;

    public async Task<Result> MarkNotificationAsReadAsync(int notificationId, string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized);

        var notification = await unitOfWork.Repository<Notification>().GetByIdAsync(notificationId);
        if (notification == null || notification.ReceiverId != userId)
            return Result.Failure(NotificationErrors.NotFound);

        notification.IsRead = true;
        unitOfWork.Repository<Notification>().Update(notification);
        await unitOfWork.CompleteAsync();

        await realTimeNotifier.SendToUserAsync(notification.ReceiverId, "NotificationRead", notificationId);
        return Result.Success();
    }

    public async Task<Result> MarkAllNotificationsAsReadAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized);

        var specification = new NotificationSpecification(n => n.ReceiverId == userId && !n.IsRead);
        var userNotifications = await unitOfWork.Repository<Notification>().GetAllWithSpecAsync(specification);

        foreach (var notification in userNotifications)
        {
            notification.IsRead = true;
            unitOfWork.Repository<Notification>().Update(notification);
        }

        await unitOfWork.CompleteAsync();
        await realTimeNotifier.SendToUserAsync(userId, "AllNotificationsRead");

        return Result.Success();
    }

    public async Task<Result> DeleteNotificationAsync(int notificationId, string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized);

        var notification = await unitOfWork.Repository<Notification>().GetByIdAsync(notificationId);
        if (notification == null || notification.ReceiverId != userId)
            return Result.Failure(NotificationErrors.NotFound);

        unitOfWork.Repository<Notification>().Delete(notification);
        await unitOfWork.CompleteAsync();
        await realTimeNotifier.SendToUserAsync(userId, "NotificationDeleted", notificationId);
        return Result.Success();
    }

    public async Task<Result> DeleteReadNotificationsAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized);

        var specification = new NotificationSpecification(n => n.ReceiverId == userId && n.IsRead);
        var readNotifications = await unitOfWork.Repository<Notification>().GetAllWithSpecAsync(specification);

        if (readNotifications.Count == 0)
            return Result.Failure(NotificationErrors.NoneReadFound);

        foreach (var notification in readNotifications)
        {
            unitOfWork.Repository<Notification>().Delete(notification);
        }

        await unitOfWork.CompleteAsync();
        await realTimeNotifier.SendToUserAsync(userId, "ReadNotificationsDeleted");
        return Result.Success();
    }

    public async Task<Result> DeleteAllNotificationsAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized);

        var specification = new NotificationSpecification(n => n.ReceiverId == userId);
        var userNotifications = await unitOfWork.Repository<Notification>().GetAllWithSpecAsync(specification);

        if (userNotifications.Count == 0)
            return Result.Failure(NotificationErrors.NoneFound);

        foreach (var notification in userNotifications)
        {
            unitOfWork.Repository<Notification>().Delete(notification);
        }

        await unitOfWork.CompleteAsync();
        await realTimeNotifier.SendToUserAsync(userId, "AllNotificationsDeleted");
        return Result.Success();
    }
}
