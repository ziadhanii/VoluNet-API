using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Http;
namespace Infrastructure.Services;

internal static class ImageUploadExtensions
{
    public static ImageUpload? ToImageUpload(this IFormFile? file)
        => file is null || file.Length == 0
            ? null
            : new ImageUpload(file.OpenReadStream(), file.FileName, file.ContentType, file.Length);
}
