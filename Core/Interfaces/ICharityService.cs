using Core.Specifications;
using Core.Common;
using Core.DTOs.Charity;

namespace Core.Interfaces;

public interface ICharityService
{
    Task<PaginatedList<CharityResponse>> GetCharitiesAsync(PagedRequest specParams);
    Task<Result<CharityResponse>> GetCharityAsync(string id);
    Task<Result> JoinAsPermanentMemberAsync(string charityId, string? volunteerId, string? volunteerFullName);
    Task<Result> LeaveCharityAsync(string charityId, string? volunteerId);
    Task<Result<List<CharityResponse>>> GetMyPermanentCharitiesAsync(string? volunteerId);
    Task<SystemStatisticsResponse> GetStatisticsAsync();
    Task<List<CharityVolunteerCountResponse>> GetCharitiesWithVolunteerCountAsync();

    /// <summary>Submit the document that proves the charity is registered.</summary>
    Task<Result<CharityVerificationResponse>> SubmitVerificationAsync(ImageUpload? document, string? charityId);

    /// <summary>Where this charity stands with verification.</summary>
    Task<Result<CharityVerificationResponse>> GetVerificationAsync(string? charityId);
}
