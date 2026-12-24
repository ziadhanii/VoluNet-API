
namespace API.Controllers;

[Authorize]
public class NotificationsController(INotificationService notificationService) : BaseApiController
{
    
    
    
    
    [HttpGet]
    public async Task<IActionResult> GetUserNotifications([FromQuery] NotificationFilterRequest request)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var notifications = await notificationService.GetUserNotificationsAsync(userId, request.Page,
            request.PageSize);

        return Ok(notifications);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetNotificationsHistory([FromQuery] NotificationFilterRequest request)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var notifications = await notificationService.GetUserNotificationsHistoryAsync(userId, request.Page,
            request.PageSize);

        return Ok(notifications);
    }

    
    
    
    
    
    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkNotificationAsRead(int id)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var isMarked = await notificationService.MarkNotificationAsReadAsync(id, userId);
        return isMarked
            ? Ok()
            : Result.Failure(NotificationErrors.NotFound).ToProblem();
    }

    
    
    
    
    [HttpPut("read")]
    public async Task<IActionResult> MarkAllNotificationsAsRead()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        await notificationService.MarkAllNotificationsAsReadAsync(userId);
        return Ok();
    }

    
    
    
    
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var isDeleted = await notificationService.DeleteNotificationAsync(id, userId);
        return isDeleted
            ? Ok()
            : Result.Failure(NotificationErrors.NotFound).ToProblem();
    }

    
    
    
    
    [HttpDelete("read")]
    public async Task<IActionResult> DeleteReadNotifications()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var isDeleted = await notificationService.DeleteReadNotificationsAsync(userId);
        return isDeleted
            ? Ok()
            : Result.Failure(NotificationErrors.NoneReadFound).ToProblem();
    }

    
    
    
    
    [HttpDelete]
    public async Task<IActionResult> DeleteAllNotifications()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var isDeleted = await notificationService.DeleteAllNotificationsAsync(userId);
        return isDeleted
            ? Ok()
            : Result.Failure(NotificationErrors.NoneFound).ToProblem();
    }
}
