using Core.Settings;

using Core.Settings;
namespace Infrastructure.Services;

public class ImageService : IImageService
{
    private readonly string _imagesPath;
    private readonly string _publicImagesPath;

    public ImageService(IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
    {
        var webRoot = webHostEnvironment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(webHostEnvironment.ContentRootPath, "wwwroot");

        _imagesPath = Path.Combine(webRoot, FileSettings.ImagesPath.TrimStart('/'));
        Directory.CreateDirectory(_imagesPath);

        var baseUrl = (configuration["baseUrl"] ?? string.Empty).TrimEnd('/');
        _publicImagesPath = $"{baseUrl}{FileSettings.ImagesPath}";
    }

    public async Task<Result<string>> SaveAsync(ImageUpload? image)
    {
        if (image is null || image.Length == 0)
            return Result.Failure<string>(ImageErrors.Missing);

        var extension = Path.GetExtension(image.FileName);
        if (!FileSettings.AllowedExtensions.Contains(extension, StringComparison.OrdinalIgnoreCase))
            return Result.Failure<string>(ImageErrors.UnsupportedType);

        if (image.Length > FileSettings.MaxFileSizeInBytes)
            return Result.Failure<string>(ImageErrors.TooLarge);

        var fileName = $"{Guid.NewGuid()}{extension}";

        try
        {
            await using var target = File.Create(Path.Combine(_imagesPath, fileName));
            await image.Content.CopyToAsync(target);
        }
        catch (IOException)
        {
            return Result.Failure<string>(ImageErrors.SaveFailed);
        }

        return Result.Success($"{_publicImagesPath}/{fileName}");
    }

    public async Task<Result<string>> ReplaceAsync(ImageUpload? image, string? currentPath)
    {
        if (image is null || image.Length == 0)
            return Result.Success(currentPath ?? string.Empty);

        var saved = await SaveAsync(image);
        if (saved.IsFailure)
            return saved;

        await DeleteAsync(currentPath);

        return saved;
    }

    public async Task<Result> DeleteAsync(string? storedPath)
    {
        if (string.IsNullOrWhiteSpace(storedPath))
            return Result.Success();

        var fileName = Path.GetFileName(storedPath);
        if (string.IsNullOrWhiteSpace(fileName))
            return Result.Success();

        var filePath = Path.Combine(_imagesPath, fileName);
        if (File.Exists(filePath))
            File.Delete(filePath);

        return Result.Success();
    }
}
