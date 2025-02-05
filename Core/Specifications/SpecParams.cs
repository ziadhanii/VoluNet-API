namespace Core.Specifications;

public class SpecParams
{
    private const int MaxPageSize = 30;
    private int pageSize = 20;
    public int PageIndex { get; set; } = 1;

    public int PageSize
    {
        get => pageSize;
        set => pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }
}