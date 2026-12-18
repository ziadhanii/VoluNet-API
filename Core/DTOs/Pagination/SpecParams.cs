namespace Core.DTOs.Pagination;

public class SpecParams
{
    private const int MaxPageSize = 10;
    private int pageSize = 8;
    public int PageIndex { get; set; } = 1;

    public int PageSize
    {
        get => pageSize;
        set => pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }
}