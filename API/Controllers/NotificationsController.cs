namespace API.Controllers;

/// <summary>
/// Provides API endpoints for managing user notifications, including retrieving, marking as read, and deleting notifications.
/// </summary>
[Authorize]
public class NotificationsController(INotificationService notificationService) : BaseApiController
{
    /// <summary>
    /// Retrieves all unread notifications for the currently logged-in user.
    /// </summary>
    /// <returns>A list of unread notifications, or a 204 No Content response if no notifications are found.</returns>
    [HttpGet]
    public async Task<IActionResult> GetUserNotifications()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var notifications = await notificationService.GetUserNotificationsAsync(userId);

        return notifications.Count > 0
            ? Ok(notifications)
            : NoContent();
    }

    [HttpPost("test")]
    public async Task<IActionResult> Test()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        const string senderId = "2bd05bcf-ab2e-481e-83d4-94cdf63360e3";

        await notificationService.AddNotificationAsync(new Notification
        {
            Title = "\ud83d\udce2 Test Notification",
            Message = "\ud83d\udce2 This is a test notification",
            ReceiverId = userId,
            SenderId = senderId,
            SenderName = "\ud83d\udce2 Test Sender",
            SenderPictureUrl = "https://example.com/test.jpg",
            ReceiverName = "Test Receiver",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        return Ok(new ApiResponse(200, "Test notification sent successfully."));
    }


    /// <summary>
    /// Retrieves the history of all read notifications for the currently logged-in user.
    /// </summary>
    /// <returns>A list of read notifications, or a 204 No Content response if no notifications are found.</returns>
    [HttpGet("history")]
    public async Task<IActionResult> GetNotificationsHistory()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var notifications = await notificationService.GetUserNotificationsHistory(userId);

        return notifications.Count > 0
            ? Ok(notifications)
            : NoContent();
    }

    /// <summary>
    /// Marks a specific notification as read by its ID.
    /// </summary>
    /// <param name="id">The ID of the notification to be marked as read.</param>
    /// <returns>A 200 OK response if the notification was marked as read successfully, or a 404 Not Found response if the notification was not found.</returns>
    [HttpPut("mark-read/{id:int}")]
    public async Task<IActionResult> MarkNotificationAsRead(int id)
    {
        var isMarked = await notificationService.MarkNotificationAsReadAsync(id);
        if (!isMarked)
            return NotFound(new ApiResponse(404, "Notification not found"));

        return Ok(new ApiResponse(200, "Notification marked as read successfully."));
    }

    /// <summary>
    /// Marks all unread notifications as read for the currently logged-in user.
    /// </summary>
    /// <returns>A 200 OK response if all notifications were marked as read successfully.</returns>
    [HttpPut("mark-all-read")]
    public async Task<IActionResult> MarkAllNotificationsAsRead()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        await notificationService.MarkAllNotificationsAsReadAsync(userId);
        return Ok(new ApiResponse(200, "All notifications marked as read successfully."));
    }

    /// <summary>
    /// Deletes a specific notification by its ID.
    /// </summary>
    /// <param name="id">The ID of the notification to be deleted.</param>
    /// <returns>A 200 OK response if the notification was deleted successfully, or a 404 Not Found response if the notification was not found or does not belong to the user.</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to perform this action."));

        var isDeleted = await notificationService.DeleteNotificationAsync(id, userId);
        if (!isDeleted)
            return NotFound(new ApiResponse(404, "Notification not found or does not belong to you"));

        return Ok(new ApiResponse(200, "Notification deleted successfully."));
    }

    /// <summary>
    /// Deletes all read notifications for the currently logged-in user.
    /// </summary>
    /// <returns>A 200 OK response if all read notifications were deleted successfully, or a 404 Not Found response if no read notifications were found.</returns>
    [HttpDelete("delete-read")]
    public async Task<IActionResult> DeleteReadNotifications()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to perform this action."));

        var isDeleted = await notificationService.DeleteReadNotificationsAsync(userId);
        if (!isDeleted)
            return NotFound(new ApiResponse(404, "No read notifications found for the user."));

        return Ok(new ApiResponse(200, "All read notifications for the user have been deleted successfully."));
    }

    /// <summary>
    /// Deletes all notifications (read and unread) for the currently logged-in user.
    /// </summary>
    /// <returns>A 200 OK response if all notifications were deleted successfully, or a 404 Not Found response if no notifications were found.</returns>
    [HttpDelete("delete-all")]
    public async Task<IActionResult> DeleteAllNotifications()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "You need to log in to perform this action."));

        var isDeleted = await notificationService.DeleteAllNotificationsAsync(userId);
        if (!isDeleted)
            return NotFound(new ApiResponse(404, "No notifications found for the user."));

        return Ok(new ApiResponse(200, "All notifications for the user have been deleted successfully."));
    }

    [HttpGet("signalR-Configuration")]
    public async Task<IActionResult> GetSignalRConfiguration()
    {
        var notificationExample = new
        {
            Title = "New Message",
            Message = "You have received a new message.",
            SenderName = "John Doe",
            SenderPictureUrl = "https://example.com/johndoe.jpg",
            CreatedAt = DateTime.UtcNow
        };

        return Ok(new
        {
            HubName = "NotificationHub",
            HubUrl = $"{Request.Scheme}://{Request.Host}/hubs/notification",
            ClientMethod = "ReceiveNotification",
            ClientMethodParameters = new Notification(),
            Description = "This method is invoked on the client side when a notification is received via SignalR.",

            // Example method call from client-side
            ExampleClientMethodCall = "await connection.invoke('ReceiveNotification', notification);",

            // Parameters that the client method expects
            ExampleClientMethodParameters = new[] { "notification" },
            ExampleClientMethodParametersTypes = new[] { "Notification" },
            ExampleClientMethodParametersDescription = new[]
            {
                "The notification object containing the details of the notification."
            },

            // Example Notification Object
            ExampleClientMethodParametersExample = new[] { notificationExample },

            // Description of the notification example
            ExampleClientMethodParametersExampleDescription = new[]
            {
                "This is an example notification object that will be received by the client."
            },

            // JSON representation of the example notification
            ExampleClientMethodParametersExampleJson = new[]
            {
                "{ \"title\": \"New Message\", \"message\": \"You have received a new message.\", " +
                "\"senderName\": \"John Doe\", \"senderPictureUrl\": \"https://example.com/johndoe.jpg\", " +
                "\"createdAt\": \"2023-10-01T12:00:00Z\" }"
            },

            // Description of the JSON representation
            ExampleClientMethodParametersExampleJsonDescription = new[]
            {
                "A JSON representation of the notification object to be received by the client."
            }
        });
    }
}