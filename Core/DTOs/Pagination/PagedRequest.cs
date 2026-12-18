namespace Core.DTOs.Pagination;

/// <summary>
/// Base for every request that pages. One contract, so a caller learns paging
/// once and every list endpoint accepts the same page/pageSize pair.
/// </summary>
public abstract class PagedRequest
{
    private const int MaxPageSize = 50;
    private int pageSize = 8;

    public int Page { get; set; } = 1;

    public int PageSize
    {
        get => pageSize;
        set => pageSize = value is < 1 or > MaxPageSize ? MaxPageSize : value;
    }
}
