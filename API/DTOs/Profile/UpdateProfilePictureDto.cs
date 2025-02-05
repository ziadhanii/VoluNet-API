using Infrastructure.Settings;

namespace API.DTOs.Profile;

public class UpdateProfilePictureDto
{
    /// <summary>
    /// The new profile picture file.
    /// </summary>
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile? Picture { get; set; }
}