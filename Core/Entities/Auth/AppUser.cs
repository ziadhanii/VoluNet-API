
namespace Core.Entities.Auth;

public class AppUser : IdentityUser, ISoftDeletable, IAuditable, IHasDomainEvents
{
    public DomainEventCollection DomainEvents { get; } = new();

    public string FullName { get; set; } = string.Empty;
    public string? PictureUrl { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public bool HasAcceptedTerms { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public List<RefreshToken> RefreshTokens { get; set; } = new();

    public Volunteer? Volunteer { get; set; }
    public Charity? Charity { get; set; }
}
