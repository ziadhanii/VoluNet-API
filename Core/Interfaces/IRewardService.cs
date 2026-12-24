using Core.Contracts.Requests.Reward;

using Core.Contracts.Requests.Reward;
namespace Core.Interfaces;

public interface IRewardService
{
    Task<Result<int>> GetVolunteerPointsAsync(string volunteerId);
    Task<Result> RedeemRewardAsync(string volunteerId, int rewardId);
    Task<Result<IEnumerable<RewardResponse>>> GetAvailableRewardsAsync(string volunteerId);
    Task<Result<IEnumerable<VolunteerRewardResponse>>> GetVolunteerRewardsAsync(string volunteerId);
    Task<Result> CreateRewardAsync(CreateRewardRequest request);
    Task<Result> UpdateRewardAsync(UpdateRewardRequest request);
    Task<Result> DeleteRewardAsync(int rewardId);
}
