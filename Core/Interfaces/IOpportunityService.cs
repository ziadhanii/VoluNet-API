
namespace Core.Interfaces;

public interface IOpportunityService
{
    Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesAsync(
        OpportunitySpecParams specParams, string? userEmail);

    Task<Result<IReadOnlyList<OpportunityResponse>>> GetAllOpportunitiesAsync(string? userEmail);

    Task<Result<OpportunityResponse>> GetOpportunityAsync(int id);

    Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityNameAsync(
        OpportunitySpecParams specParams, string? volunteerId);

    Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityIdAsync(
        string charityId, OpportunitySpecParams specParams, string? volunteerId);

    Task<IReadOnlyList<string>> GetCharityNamesAsync();

    Task<Result<OpportunityResponse>> CreateOpportunityAsync(CreateOpportunityRequest request, string? userId);

    Task<Result<OpportunityResponse>> UpdateOpportunityAsync(int id, UpdateOpportunityRequest request,
        string? userId);

    Task<Result> DeleteOpportunityAsync(int id, string? userId);

    Task<Result> ReportAsync(int opportunityId, string? volunteerId, ReportOpportunityRequest request);

    Task<Result> SaveAsync(int opportunityId, string? volunteerId);

    Task<Result> UnsaveAsync(int opportunityId, string? volunteerId);
}
