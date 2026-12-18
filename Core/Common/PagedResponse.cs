namespace Core.Common;

/// <summary>
/// The shape every list endpoint returns when it pages: the page of items and
/// how many exist in total.
/// </summary>
public record PagedResponse<T>(IEnumerable<T> Items, int TotalCount);
