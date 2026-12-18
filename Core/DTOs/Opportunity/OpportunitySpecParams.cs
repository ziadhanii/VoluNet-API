using Core.DTOs.Pagination;
using Core.Enums;

namespace Core.DTOs.Opportunity;

public class OpportunitySpecParams : PagedRequest
{
    public SortOption? Sort { get; set; }

    public CategoryTypeEnum? Category { get; set; }

    private string? search;

    public string? Search
    {
        get => search;
        set => search = value?.Trim();
    }

    private string? charityName;

    public string? CharityName
    {
        get => charityName;
        set => charityName = value?.Trim();
    }
}
