using Core.Contracts.Requests.Reward;

using Core.Contracts.Requests.Reward;
namespace Core.Interfaces;

public interface IRewardService
{
    Task<Result<int>> GetVolunteerPoints(string volunteerId);
    Task<Result> RedeemReward(string volunteerId, int rewardId);
    Task<Result<IEnumerable<RewardResponse>>> GetAvailableRewards(string volunteerId);
    Task<Result<IEnumerable<VolunteerRewardResponse>>> GetVolunteerRewards(string volunteerId);
    Task<Result> CreateReward(CreateRewardRequest request);
    Task<Result> UpdateReward(UpdateRewardRequest request);
    Task<Result> DeleteReward(int rewardId);
}
