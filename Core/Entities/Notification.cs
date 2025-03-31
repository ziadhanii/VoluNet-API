namespace Core.Entities;

public class Notification : BaseEntity
{
    public string? SenderId { get; set; } = string.Empty;
    public string? SenderName { get; set; } = string.Empty;
    public string? SenderPictureUrl { get; set; } = string.Empty;

    public string? ReceiverId { get; set; } = string.Empty;
    public string? ReceiverName { get; set; } = string.Empty;

    public string? Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}