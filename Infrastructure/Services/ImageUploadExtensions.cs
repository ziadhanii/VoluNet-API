using Core.Common;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services;

/// <summary>
/// Bridges the upload a controller receives to the framework-free contract the
/// image service takes. It lives here, not in Core, so the centre of the
/// application never sees IFormFile.
/// </summary>
internal static class ImageUploadExtensions
{
    public static ImageUpload? ToImageUpload(this IFormFile? file)
        => file is null || file.Length == 0
            ? null
            : new ImageUpload(file.OpenReadStream(), file.FileName, file.ContentType, file.Length);
}
