namespace Core.Entities;

public class NotificationPreference : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public NotificationCategory Category { get; set; }
    public bool InApp { get; set; } = true;
    public bool Email { get; set; }
}
