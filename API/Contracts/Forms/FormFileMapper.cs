namespace API.Contracts.Forms;

public static class FormFileMapper
{
    public static ImageUpload? ToImageUpload(this IFormFile? file)
        => file is null || file.Length == 0
            ? null
            : new ImageUpload(file.OpenReadStream(), file.FileName, file.ContentType, file.Length);
}
