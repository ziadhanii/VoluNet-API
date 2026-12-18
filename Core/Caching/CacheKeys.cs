namespace Core.Caching;

/// <summary>
/// The only place a cache key is built. Every key starts with its resource, so
/// removing that prefix removes exactly the entries that belong to it and nothing
/// else.
/// </summary>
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
