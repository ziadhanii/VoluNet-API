namespace Core.Common;

public class BaseEntity : ISoftDeletable, IAuditable, IHasDomainEvents
{
    public int Id { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public DomainEventCollection DomainEvents { get; } = new();
}
