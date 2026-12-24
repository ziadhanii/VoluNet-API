using Core.Contracts.Requests.Admin;

using Core.Contracts.Requests.Admin;
namespace Core.Interfaces;

public interface IAdminService
{
    Task<Result<List<AdminAccountResponse>>> GetCharitiesAsync();
    Task<Result<List<AdminAccountResponse>>> GetVolunteersAsync();
    Task<Result> SuspendCharityAsync(string charityId, string reason);
    Task<Result> SuspendVolunteerAsync(string volunteerId, string reason);
    Task<Result> RemoveOpportunityAsync(int opportunityId, string reason);

    
    Task<Result> ApproveCharityAsync(string charityId);

    
    Task<Result> RejectCharityAsync(string charityId, string reason);

    Task<Result<AdminCharityDetailResponse>> GetCharityAsync(string charityId);
    Task<Result<AdminVolunteerDetailResponse>> GetVolunteerAsync(string volunteerId);
    Task<Result> RestoreCharityAsync(string charityId);
    Task<Result> RestoreVolunteerAsync(string volunteerId);
    Task<Result<PaginatedList<AdminOpportunityResponse>>> GetOpportunitiesAsync(AdminOpportunityFilterRequest request);
    Task<Result> RestoreOpportunityAsync(int opportunityId);
    Task<Result<AdminStatisticsResponse>> GetStatisticsAsync();
    Task<Result<PaginatedList<AuditEntryResponse>>> GetAuditTrailAsync(AuditFilterRequest request);
    Task<Result<List<AdminRewardResponse>>> GetRewardsAsync();
    Task<Result<AdminLookupsResponse>> GetLookupsAsync();

    Task<Result<List<OpportunityReportResponse>>> GetReportsAsync(OpportunityReportStatus? status);

    Task<Result> UpdateReportStatusAsync(int id, OpportunityReportStatus status);
}
