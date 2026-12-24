
namespace Core.Contracts.Requests.Opportunity;

public class OpportunitySpecificationParams : PagedRequest
{
    public string? Sort { get; set; }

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

    
    public DateOnly? FromDate { get; set; }

    
    public DateOnly? ToDate { get; set; }

    
    public string? Location
    {
        get => location;
        set => location = value?.Trim();
    }

    
    public bool? HasSpace { get; set; }

    private string? location;

    public string? CharityId { get; set; }

    public bool SavedByMe { get; set; }
}
