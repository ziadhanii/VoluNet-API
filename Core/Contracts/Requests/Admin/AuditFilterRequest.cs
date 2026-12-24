using Core.Contracts.Requests.Pagination;

namespace Core.Contracts.Requests.Admin;

public class AuditFilterRequest : PagedRequest
{
    public string? EntityName { get; set; }
    public string? UserId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
