using Core.DTOs.Pagination;

namespace Core.DTOs.Admin;

public class AdminOpportunityFilterRequest : PagedRequest
{
    public string? Search { get; set; }
    public bool? TakenDownOnly { get; set; }
}
