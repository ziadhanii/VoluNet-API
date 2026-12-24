using Core.Contracts.Requests.Pagination;

namespace Core.Contracts.Requests.Admin;

public class AdminOpportunityFilterRequest : PagedRequest
{
    public string? Search { get; set; }
    public bool? TakenDownOnly { get; set; }
}
