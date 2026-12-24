using Core.Contracts.Requests.Reward;

namespace Core.Interfaces;

public interface IRewardService
{
    Task<Result<int>> GetVolunteerPointsAsync(string volunteerId);
    Task<Result> RedeemRewardAsync(string volunteerId, int rewardId);
    Task<Result<ListingResult>> GetRewardListingAsync(string volunteerId, bool onlyMine);
    Task<Result> CreateRewardAsync(CreateRewardRequest request);
    Task<Result> UpdateRewardAsync(int id, UpdateRewardRequest request);
    Task<Result> DeleteRewardAsync(int rewardId);
}
