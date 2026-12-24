
namespace Core.Contracts.Requests.VolunteerOpportunity;

public class VolunteerApplicationFilterRequest : PagedRequest
{
    public VolunteerOpportunityStatus? Status { get; set; }
}
