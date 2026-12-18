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

    /// <summary>Only opportunities that start on or after this day.</summary>
    public DateOnly? FromDate { get; set; }

    /// <summary>Only opportunities that end on or before this day.</summary>
    public DateOnly? ToDate { get; set; }

    /// <summary>Only opportunities whose location contains this text.</summary>
    public string? Location
    {
        get => location;
        set => location = value?.Trim();
    }

    /// <summary>Only opportunities that still have room for another volunteer.</summary>
    public bool? HasSpace { get; set; }

    private string? location;
}
