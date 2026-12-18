namespace Core.Common;

public static class Sorting
{
    public static bool TryParse<T>(string? sort,
        IReadOnlyDictionary<string, Expression<Func<T, object>>> whitelist,
        out Expression<Func<T, object>>? orderBy,
        out bool descending)
    {
        orderBy = null;
        descending = false;

        if (string.IsNullOrWhiteSpace(sort))
            return true;

        var parts = sort.Split(':', StringSplitOptions.TrimEntries);
        var field = parts[0];

        if (!whitelist.TryGetValue(field, out var selector))
            return false;

        orderBy = selector;
        descending = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

        return true;
    }

    public static IEnumerable<string> Allowed<T>(IReadOnlyDictionary<string, Expression<Func<T, object>>> whitelist)
        => whitelist.Keys.OrderBy(key => key);
}
