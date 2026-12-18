using Core.Interfaces;
using Core.Settings;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public class ImageUrlResolver(IConfiguration configuration) : IImageUrlResolver
{
    public string Resolve(string? storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
            return string.Empty;

        if (storedFileName.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            storedFileName.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return storedFileName;

        var baseUrl = (configuration["baseUrl"] ?? string.Empty).TrimEnd('/');
        var imagesPath = FileSettings.ImagesPath.Trim('/');
        var fileName = storedFileName.TrimStart('/');

        return string.IsNullOrEmpty(baseUrl)
            ? $"/{imagesPath}/{fileName}"
            : $"{baseUrl}/{imagesPath}/{fileName}";
    }
}
