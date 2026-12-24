namespace API.Controllers;

[Authorize]
public class NotificationsController(INotificationService notificationService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetUserNotifications([FromQuery] NotificationFilterRequest request)
    {
        var result = await notificationService.GetUserNotificationsAsync(User.GetId(), request.Page, request.PageSize);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetNotificationsHistory([FromQuery] NotificationFilterRequest request)
    {
        var result = await notificationService.GetUserNotificationsHistoryAsync(User.GetId(), request.Page,
            request.PageSize);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkNotificationAsRead(int id)
    {
        var result = await notificationService.MarkNotificationAsReadAsync(id, User.GetId());

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPut("read")]
    public async Task<IActionResult> MarkAllNotificationsAsRead()
    {
        var result = await notificationService.MarkAllNotificationsAsReadAsync(User.GetId());

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var result = await notificationService.DeleteNotificationAsync(id, User.GetId());

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpDelete("read")]
    public async Task<IActionResult> DeleteReadNotifications()
    {
        var result = await notificationService.DeleteReadNotificationsAsync(User.GetId());

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAllNotifications()
    {
        var result = await notificationService.DeleteAllNotificationsAsync(User.GetId());

        return result.IsSuccess ? Ok() : result.ToProblem();
    }
}
