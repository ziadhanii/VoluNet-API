namespace API.Helpers.PictureResolver;

public abstract class PictureUrlResolverBase<TSource, TDestination> : IValueResolver<TSource, TDestination, string>
{
    private readonly IConfiguration _configuration;

    protected PictureUrlResolverBase(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string Resolve(TSource source, TDestination destination, string destMember, ResolutionContext context)
    {
        var pictureUrlValue = GetPictureUrlFromSource(source);
        
        if (!string.IsNullOrEmpty(pictureUrlValue) &&
            (pictureUrlValue.StartsWith("http://") || pictureUrlValue.StartsWith("https://")))
            return pictureUrlValue;
        
        
        return !string.IsNullOrEmpty(pictureUrlValue)
            ? $"{_configuration["baseUrl"]}{_configuration["ImagesPath"]}/{pictureUrlValue}"
            : string.Empty;
    }

    /// <summary>
    /// Abstract method that subclasses should implement to extract the picture URL from the source object.
    /// </summary>
    protected abstract string GetPictureUrlFromSource(TSource source);
}