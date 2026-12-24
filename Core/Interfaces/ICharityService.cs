
namespace Core.Interfaces;

public interface ICharityService
{
    Task<Result<ListingResult>> GetCharityListingAsync(PagedRequest specificationParams, string? volunteerId,
        bool onlyMine);
    Task<Result<CharityResponse>> GetCharityAsync(string id);
    Task<Result> JoinAsPermanentMemberAsync(string charityId, string? volunteerId, string? volunteerFullName);
    Task<Result> LeaveCharityAsync(string charityId, string? volunteerId);
    Task<Result<SystemStatisticsResponse>> GetStatisticsAsync();
    Task<Result<List<CharityVolunteerCountResponse>>> GetCharitiesWithVolunteerCountAsync();

    
    Task<Result<CharityVerificationResponse>> SubmitVerificationAsync(ImageUpload? document, string? charityId);

    
    Task<Result<CharityVerificationResponse>> GetVerificationAsync(string? charityId);

    Task<Result<VolunteerIdentityResponse>> VerifyVolunteerIdentityAsync(string volunteerId, string? charityId,
        string nationalId);
}
