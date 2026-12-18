namespace Core.Interfaces;

/// <summary>
/// The one place that stores, replaces and removes images. Every method returns
/// the value the caller keeps on its entity: the full path of the image, ready
/// for a client to load, so nothing downstream builds a URL of its own.
/// </summary>
public interface IImageService
{
    Task<Result<string>> SaveAsync(ImageUpload? image);

    Task<Result<string>> ReplaceAsync(ImageUpload? image, string? currentPath);

    Task<Result> DeleteAsync(string? storedPath);
}
