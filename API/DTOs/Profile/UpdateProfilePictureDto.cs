
namespace API.DTOs.Profile;

public class UpdateProfilePictureDto
{
    /// <summary>
    /// The new profile picture file.
    /// </summary>
    public IFormFile? Picture { get; set; }
}