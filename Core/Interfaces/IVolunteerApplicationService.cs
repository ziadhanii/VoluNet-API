using Core.DTOs.VolunteerOpportunity;

using Core.DTOs.VolunteerOpportunity;
namespace Core.Interfaces;

public interface IVolunteerApplicationService
{
    Task<Result<List<VolunteerOpportunityResponse>>> GetCharityApplicationsAsync(
        VolunteerApplicationFilterRequest request, string? charityId);

    Task<Result<PaginatedList<OpportunityApplicationResponse>>> GetVolunteerApplicationsAsync(
        PagedRequest specParams, string? volunteerId);

    Task<Result> SubmitApplicationAsync(int opportunityId, string? volunteerId, string? volunteerName);

    Task<Result> ApproveApplicationAsync(int id);

    Task<Result> RejectApplicationAsync(int id);

    Task<Result> SetRejectionReasonAsync(int id, RejectionReasonRequest request);

    Task<Result> CancelApplicationAsync(int applicationId, string? volunteerId, string? volunteerName);

    Task<Result> RateVolunteerAsync(int id, RateVolunteerRequest request);
}
