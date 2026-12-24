namespace Core.Contracts.Responses.Profile;

public class CharityProfileResponse
{
    public string Id { get; set; }
    public string? FullName { get; set; } = string.Empty;
    public string? UserName { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }
    public string? PictureUrl { get; set; }

    public string? WebsiteUrl { get; set; }
    public string? FacebookLink { get; set; }
    public string? InstagramLink { get; set; }
    public string? RegistrationNumber { get; set; }
}