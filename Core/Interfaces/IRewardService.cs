using Core.Entities;

namespace Core.Interfaces
{
    public interface IRewardService
    {
        Task<int> GetVolunteerPoints(string volunteerId);
        Task<bool> RedeemReward(string volunteerId, int rewardId);
        Task<IEnumerable<Reward>> GetAvailableRewards(string volunteerId);
        Task<IEnumerable<VolunteerReward>> GetVolunteerRewards(string volunteerId);
        Task<Reward?> GetRewardById(int rewardId);
        Task<bool> CreateReward(Reward reward);
        Task<bool> UpdateReward(Reward reward);
        Task<bool> DeleteReward(int rewardId);
    }
}