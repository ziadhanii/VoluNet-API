namespace Core.Attributes;

public class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly string _allowedExtensions;

    public AllowedExtensionsAttribute(string allowedExtensions)
    {
        _allowedExtensions = allowedExtensions;
    }

    protected override ValidationResult? IsValid
        (object? value, ValidationContext validationContext)
    {
        var file = value as IFormFile;

        if (file is null) return ValidationResult.Success;

        var extension = Path.GetExtension(file.FileName);

        var isAllowed = _allowedExtensions.Split(',').Contains(extension, StringComparer.OrdinalIgnoreCase);

        return !isAllowed
            ? new ValidationResult(
                $"The file type '{extension}' is not allowed. Supported file types for picture are: {_allowedExtensions}.")
            : ValidationResult.Success;
    }
}