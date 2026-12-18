
namespace Core.DTOs.Profile;

public class UpdateProfilePictureRequest
{
    /// <summary>
    /// The new profile picture file.
    /// </summary>
    public IFormFile? Picture { get; set; }
}