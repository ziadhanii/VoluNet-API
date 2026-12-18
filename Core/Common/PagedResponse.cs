namespace Core.Common;

public record PagedResponse<T>(IEnumerable<T> Items, int TotalCount);
