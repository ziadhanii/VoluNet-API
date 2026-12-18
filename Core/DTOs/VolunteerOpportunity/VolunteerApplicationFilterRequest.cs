using Core.DTOs.Pagination;
using Core.Enums;

namespace Core.DTOs.VolunteerOpportunity;

public class VolunteerApplicationFilterRequest : PagedRequest
{
    public VolunteerOpportunityStatus? Status { get; set; }
}
