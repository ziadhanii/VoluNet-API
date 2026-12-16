namespace API.Helpers.PictureResolver;

public static class PictureUrlHelper
{
    public static string Resolve(IConfiguration configuration, string? pictureUrlValue)
    {
        if (string.IsNullOrWhiteSpace(pictureUrlValue))
            return string.Empty;

        if (pictureUrlValue.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            pictureUrlValue.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return pictureUrlValue;

        var baseUrl = (configuration["baseUrl"] ?? string.Empty).TrimEnd('/');
        var imagesPath = (configuration["ImagesPath"] ?? string.Empty).Trim('/');
        var relativePath = pictureUrlValue.TrimStart('/');

        return string.IsNullOrEmpty(imagesPath)
            ? $"{baseUrl}/{relativePath}"
            : $"{baseUrl}/{imagesPath}/{relativePath}";
    }
}
