using Core.Contracts.Requests.Notification;

using Core.Contracts.Requests.Notification;
namespace Infrastructure.Services;

public class NotificationService(
    IUnitOfWork unitOfWork,
    IRealTimeNotifier realTimeNotifier,
    UserManager<AppUser> userManager,
    IEmailService emailService,
    IMapper mapper,
    ILogger<NotificationService> logger)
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

    private async Task SendNotificationEmailAsync(Notification notification)
    {
        if (string.IsNullOrEmpty(notification.ReceiverId))
            return;

        var receiverUser = await userManager.FindByIdAsync(notification.ReceiverId);
        if (receiverUser?.Email == null) return;

        var emailBody = CreateNotificationEmailTemplate(notification);
        var subject = $"Taw3ny - {notification.Title}";

        var sent = await emailService.SendEmailAsync(receiverUser.Email, subject, emailBody);
        if (sent.IsFailure)
            logger.LogWarning("The notification was stored but its email could not be sent: {Code}", sent.Error.Code);
    }

    private string CreateNotificationEmailTemplate(Notification notification)
    {
        var senderImageUrl = !string.IsNullOrEmpty(notification.SenderPictureUrl)
            ? notification.SenderPictureUrl
            : "https://via.placeholder.com/60";

        
        var (primaryColor, icon) = GetNotificationStyle(notification.Title);

        return $@"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Taw3ny Notification</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: #333;
        }}
        .container {{
            max-width: 600px;
            margin: 40px auto;
            background: #ffffff;
            border-radius: 15px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.1);
            overflow: hidden;
        }}
        .header {{
            background: linear-gradient(135deg, {primaryColor} 0%, {GetDarkerColor(primaryColor)} 100%);
            color: white;
            padding: 30px;
            text-align: center;
            position: relative;
        }}
        .header::before {{
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: url('data:image/svg+xml,<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100""><circle cx=""20"" cy=""20"" r=""2"" fill=""rgba(255,255,255,0.1)""/><circle cx=""80"" cy=""30"" r=""1.5"" fill=""rgba(255,255,255,0.1)""/><circle cx=""40"" cy=""70"" r=""1"" fill=""rgba(255,255,255,0.1)""/></svg>') repeat;
        }}
        .header h1 {{
            margin: 0;
            font-size: 28px;
            font-weight: 700;
            position: relative;
            z-index: 1;
        }}
        .header .subtitle {{
            margin: 10px 0 0 0;
            opacity: 0.9;
            font-size: 16px;
            position: relative;
            z-index: 1;
        }}
        .content {{
            padding: 40px;
        }}
        .notification-card {{
            background: #f8f9fa;
            border-radius: 12px;
            padding: 25px;
            margin-bottom: 30px;
            border-left: 5px solid {primaryColor};
            position: relative;
        }}
        .sender-info {{
            display: flex;
            align-items: center;
            margin-bottom: 20px;
        }}
        .sender-avatar {{
            width: 60px;
            height: 60px;
            border-radius: 50%;
            margin-left: 15px;
            border: 3px solid {primaryColor};
        }}
        .sender-details h3 {{
            margin: 0;
            color: #333;
            font-size: 18px;
        }}
        .sender-details .timestamp {{
            color: #666;
            font-size: 14px;
            margin-top: 5px;
        }}
        .notification-title {{
            font-size: 20px;
            font-weight: 600;
            color: #2c3e50;
            margin-bottom: 15px;
            display: flex;
            align-items: center;
        }}
        .notification-icon {{
            font-size: 24px;
            margin-left: 10px;
        }}
        .notification-message {{
            font-size: 16px;
            line-height: 1.6;
            color: #555;
            background: white;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #e0e0e0;
        }}
        .action-button {{
            display: inline-block;
            background: linear-gradient(135deg, {primaryColor} 0%, {GetDarkerColor(primaryColor)} 100%);
            color: white;
            padding: 15px 30px;
            text-decoration: none;
            border-radius: 25px;
            font-weight: 600;
            margin-top: 25px;
            transition: all 0.3s ease;
            box-shadow: 0 4px 15px rgba(76, 175, 80, 0.3);
        }}
        .action-button:hover {{
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(76, 175, 80, 0.4);
        }}
        .footer {{
            background: #f8f9fa;
            padding: 30px;
            text-align: center;
            border-top: 1px solid #e0e0e0;
        }}
        .footer p {{
            margin: 0;
            color: #666;
            font-size: 14px;
        }}
        .social-links {{
            margin-top: 20px;
        }}
        .social-links a {{
            display: inline-block;
            width: 40px;
            height: 40px;
            background: {primaryColor};
            color: white;
            border-radius: 50%;
            margin: 0 10px;
            line-height: 40px;
            text-decoration: none;
            transition: all 0.3s ease;
        }}
        .social-links a:hover {{
            background: {GetDarkerColor(primaryColor)};
            transform: translateY(-2px);
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{icon} Taw3ny</h1>
            <p class='subtitle'>منصة العمل التطوعي</p>
        </div>
        
        <div class='content'>
            <div class='notification-card'>
                <div class='sender-info'>
                    <img src='{senderImageUrl}' alt='صورة المرسل' class='sender-avatar'>
                    <div class='sender-details'>
                        <h3>{notification.SenderName ?? "النظام"}</h3>
                        <div class='timestamp'>{notification.CreatedAt:yyyy/MM/dd - HH:mm}</div>
                    </div>
                </div>
                
                <div class='notification-title'>
                    <span class='notification-icon'>{icon}</span>
                    {notification.Title}
                </div>
                
                <div class='notification-message'>
                    {notification.Message}
                </div>
                
                <a href='#' class='action-button'>
                    عرض التفاصيل في Taw3ny
                </a>
            </div>
        </div>
        
        <div class='footer'>
            <p>هذه رسالة تلقائية من منصة Taw3ny</p>
            <p>يرجى عدم الرد على هذا الإيميل</p>
            
            <div class='social-links'>
                <a href='#'>📧</a>
                <a href='#'>📱</a>
                <a href='#'>🌐</a>
            </div>
        </div>
    </div>
</body>
</html>";
    }

    private (string primaryColor, string icon) GetNotificationStyle(string? title)
    {
        if (string.IsNullOrEmpty(title)) return ("#4CAF50", "🔔");
        
        var lowerTitle = title.ToLower();
        
        return lowerTitle switch
        {
            var t when t.Contains("فرصة") || t.Contains("opportunity") => ("#2196F3", "🎯"),
            var t when t.Contains("قبول") || t.Contains("موافقة") || t.Contains("approved") => ("#4CAF50", "✅"),
            var t when t.Contains("رفض") || t.Contains("rejected") => ("#F44336", "❌"),
            var t when t.Contains("رسالة") || t.Contains("message") => ("#FF9800", "💬"),
            var t when t.Contains("مكافأة") || t.Contains("reward") => ("#FFD700", "🏆"),
            var t when t.Contains("تذكير") || t.Contains("reminder") => ("#9C27B0", "⏰"),
            var t when t.Contains("تحديث") || t.Contains("update") => ("#00BCD4", "🔄"),
            var t when t.Contains("إنجاز") || t.Contains("achievement") => ("#4CAF50", "🎉"),
            var t when t.Contains("تحذير") || t.Contains("warning") => ("#FF5722", "⚠️"),
            _ => ("#4CAF50", "🔔")
        };
    }

    private string GetDarkerColor(string hexColor)
    {
        return hexColor switch
        {
            "#4CAF50" => "#45a049",
            "#2196F3" => "#1976D2",
            "#F44336" => "#D32F2F",
            "#FF9800" => "#F57C00",
            "#FFD700" => "#FFA000",
            "#9C27B0" => "#7B1FA2",
            "#00BCD4" => "#0097A7",
            "#FF5722" => "#E64A19",
            _ => "#45a049"
        };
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
