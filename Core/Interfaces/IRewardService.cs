using Core.Abstractions;
using Core.Entities;

namespace Core.Interfaces;

public interface IRewardService
{
    Task<Result<int>> GetVolunteerPoints(string volunteerId);
    Task<Result> RedeemReward(string volunteerId, int rewardId);
    Task<Result<IEnumerable<Reward>>> GetAvailableRewards(string volunteerId);
    Task<Result<IEnumerable<VolunteerReward>>> GetVolunteerRewards(string volunteerId);
    Task<Result<Reward>> GetRewardById(int rewardId);
    Task<Result> CreateReward(Reward reward);
    Task<Result> UpdateReward(Reward reward);
    Task<Result> DeleteReward(int rewardId);
}
