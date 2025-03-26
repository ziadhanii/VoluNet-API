namespace Core.Entities.Auth;

public class Account : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? PictureUrl { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public bool HasAcceptedTerms { get; set; }
    public List<RefreshToken>? RefreshTokens { get; set; } = new();

}