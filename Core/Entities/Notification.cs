namespace Core.Entities;

public class Notification : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
    public string? CharityName { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}