using Core.Settings;
using FluentValidation;

namespace API.Validators;

public static class PictureRules
{
    /// <summary>
    /// Rejects a picture whose extension is not in <see cref="FileSettings.AllowedExtensions"/>.
    /// A missing file passes; mark the property NotNull when the picture is required.
    /// </summary>
    public static IRuleBuilderOptions<T, IFormFile?> AllowedPictureExtension<T>(
        this IRuleBuilder<T, IFormFile?> rule)
        => rule.Must(file => file is null || IsAllowed(file.FileName))
            .WithMessage(
                $"The file type is not allowed. Supported file types for picture are: {FileSettings.AllowedExtensions}.");

    private static bool IsAllowed(string fileName)
    {
        var extension = Path.GetExtension(fileName);

        return FileSettings.AllowedExtensions
            .Split(',')
            .Contains(extension, StringComparer.OrdinalIgnoreCase);
    }
}
