namespace Core.DTOs.Profile;

public class UpdateCharityProfileRequest
{
    public string? FullName { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }

    [AllowedExtensions(FileSettings.AllowedExtensions)]
    public IFormFile? PictureImage { get; set; }

    public string? WebsiteUrl { get; set; }
    public string? FacebookLink { get; set; }
    public string? InstagramLink { get; set; }
    public string? RegistrationNumber { get; set; }
}