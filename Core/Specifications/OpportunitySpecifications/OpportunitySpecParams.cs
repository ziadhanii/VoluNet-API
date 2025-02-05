using Core.Constants;

namespace Core.Specifications.OpportunitySpecifications;

public class OpportunitySpecParams
{
    private const int MaxPageSize = 30;
    private int pageSize = 20;
    public int PageIndex { get; set; } = 1;

    public int PageSize
    {
        get => pageSize;
        set => pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }  


    public SortOption? Sort { get; set; }
    public CategoryTypeEnum? Category { get; set; }
    
    private string? search;

    public string? Search
    {
        get => search;
        set => search = value?.Trim();
    }
}