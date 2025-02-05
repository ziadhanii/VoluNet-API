namespace API.Helpers.PictureResolver;

public class PictureUrlResolver<TSource, TDestination> : IValueResolver<TSource, TDestination, string>
{
    private readonly IConfiguration _configuration;

    public PictureUrlResolver(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string Resolve(TSource source, TDestination destination, string destMember, ResolutionContext context)
    {
        var pictureUrlProperty = typeof(TSource).GetProperty("PictureUrl");
        if (pictureUrlProperty == null) return string.Empty;

        var pictureUrlValue = pictureUrlProperty.GetValue(source)?.ToString();

        if (!string.IsNullOrEmpty(pictureUrlValue) &&
            (pictureUrlValue.StartsWith("http://") || pictureUrlValue.StartsWith("https://")))
            return pictureUrlValue;


        return !string.IsNullOrEmpty(pictureUrlValue)
            ? $"{_configuration["baseUrl"]}{_configuration["ImagesPath"]}/{pictureUrlValue}"
            : string.Empty;
    }
    
}