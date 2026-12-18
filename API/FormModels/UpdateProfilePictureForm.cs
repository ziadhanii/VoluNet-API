namespace API.FormModels;

public class UpdateProfilePictureForm
{
    public IFormFile? Picture { get; set; }

    public UpdateProfilePictureRequest ToRequest() => new()
    {
        Picture = Picture.ToImageUpload(),
    };
}
