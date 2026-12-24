using Core.Contracts.Requests.VolunteerOpportunity;

using Core.Contracts.Requests.VolunteerOpportunity;
namespace Core.Interfaces;

public interface IVolunteerApplicationService
{
    Task<Result<List<VolunteerOpportunityResponse>>> GetCharityApplicationsAsync(
        VolunteerApplicationFilterRequest request, string? charityId);

    Task<Result<PaginatedList<OpportunityApplicationResponse>>> GetVolunteerApplicationsAsync(
        PagedRequest specificationParams, string? volunteerId);

    Task<Result> SubmitApplicationAsync(int opportunityId, string? volunteerId, string? volunteerName);

    Task<Result> ApproveApplicationAsync(int id, string? charityId);

    Task<Result> RejectApplicationAsync(int id, string? charityId);

    Task<Result> SetRejectionReasonAsync(int id, RejectionReasonRequest request);

    Task<Result> CancelApplicationAsync(int applicationId, string? volunteerId, string? volunteerName);

    Task<Result> RateVolunteerAsync(int id, RateVolunteerRequest request);

    Task<Result<ApplicationVolunteerRecordResponse>> GetApplicationVolunteerRecordAsync(int id, string? charityId);
}
