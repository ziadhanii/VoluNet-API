namespace Core.Caching;

public static class CacheKeys
{
    private const string Root = "volunet";

    public static string Prefix(CacheResource resource)
        => $"{Root}:{resource}";

    public static string For(CacheResource resource, params string[] parts)
    {
        var prefix = Prefix(resource);

        return parts.Length == 0
            ? prefix
            : $"{prefix}:{string.Join(':', parts)}";
    }
}
