
namespace Core.Entities.Auth;

public class AppUser : IdentityUser, ISoftDeletable, IAuditable, IHasDomainEvents
{
    public DomainEventCollection DomainEvents { get; } = new();

    public string FullName { get; private set; } = string.Empty;
    public string? PictureUrl { get; private set; } = string.Empty;
    public string? Description { get; private set; } = string.Empty;
    public string? Address { get; private set; } = string.Empty;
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

    public static AppUser Register(string fullName, string email, string? phoneNumber, bool hasAcceptedTerms)
        => new()
        {
            FullName = fullName,
            Email = email,
            UserName = email.Split('@')[0],
            PhoneNumber = phoneNumber,
            HasAcceptedTerms = hasAcceptedTerms
        };

    public void UpdateProfile(UserProfileDetails details)
    {
        FullName = details.FullName ?? FullName;
        UserName = details.UserName ?? UserName;
        Email = details.Email ?? Email;
        PhoneNumber = details.PhoneNumber ?? PhoneNumber;
        Address = details.Address ?? Address;
        Description = details.Description ?? Description;
    }

    public void ChangePicture(string? pictureUrl) => PictureUrl = pictureUrl;

    public void KeepOnlyActiveRefreshTokens()
        => RefreshTokens = RefreshTokens.Where(token => token.IsActive).ToList();
}
