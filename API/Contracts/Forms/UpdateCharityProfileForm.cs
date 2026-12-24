namespace API.Contracts.Forms;

public class UpdateCharityProfileForm
{
    public string? FullName { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }
    public IFormFile? PictureImage { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? FacebookLink { get; set; }
    public string? InstagramLink { get; set; }
    public string? RegistrationNumber { get; set; }

    public UpdateCharityProfileRequest ToRequest() => new()
    {
        FullName = FullName,
        UserName = UserName,
        Email = Email,
        PhoneNumber = PhoneNumber,
        Address = Address,
        Description = Description,
        PictureImage = PictureImage.ToImageUpload(),
        WebsiteUrl = WebsiteUrl,
        FacebookLink = FacebookLink,
        InstagramLink = InstagramLink,
        RegistrationNumber = RegistrationNumber,
    };
}
