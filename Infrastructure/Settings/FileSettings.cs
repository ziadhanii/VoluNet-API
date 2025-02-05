namespace Infrastructure.Settings;

public static class FileSettings
{
    public const string ImagesPath = "/assets/images/profiles";
    public const string AllowedExtensions = ".jpg,.jpeg,.png";
    private const int MaxFileSizeInMB = 1;
    public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;
}