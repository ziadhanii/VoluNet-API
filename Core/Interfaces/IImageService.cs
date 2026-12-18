namespace Core.Interfaces;

public interface IImageService
{
    Task<Result<string>> SaveAsync(ImageUpload? image);

    Task<Result<string>> ReplaceAsync(ImageUpload? image, string? currentPath);

    Task<Result> DeleteAsync(string? storedPath);
}
