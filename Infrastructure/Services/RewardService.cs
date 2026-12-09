namespace Infrastructure.Services;

public class RewardService(IUnitOfWork unitOfWork) : IRewardService
{
    public async Task<int> GetVolunteerPoints(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        return volunteer?.TotalPoints ?? 0;
    }

    public async Task<bool> RedeemReward(string volunteerId, int rewardId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        var reward = await unitOfWork.Repository<Reward>().GetByIdAsync(rewardId);

        if (volunteer == null || reward == null) return false;

        var existingRewardSpec = new VolunteerRewardSpecification(vr =>
            vr.VolunteerId == volunteerId && vr.RewardId == rewardId);
        var existingRewards = await unitOfWork.Repository<VolunteerReward>()
            .GetAllWithSpecAsync(existingRewardSpec);

        if (existingRewards.Any()) return false; // Already redeemed this reward

        // Check if volunteer has enough points
        if (volunteer.TotalPoints < reward.PointsRequired) return false;

        var volunteerReward = new VolunteerReward
        {
            VolunteerId = volunteerId,
            RewardId = rewardId,
            EarnedAt = DateTime.UtcNow,
            IsRedeemed = true,
            RedeemedAt = DateTime.UtcNow
        };

        // Deduct points
        volunteer.TotalPoints -= reward.PointsRequired;

        // Update volunteer and add reward record
        unitOfWork.Repository<Volunteer>().Update(volunteer);
        await unitOfWork.Repository<VolunteerReward>().AddAsync(volunteerReward);
        await unitOfWork.CompleteAsync();

        return true;
    }

    public async Task<IEnumerable<Reward>> GetAvailableRewards(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer == null) return [];

        var volunteerRewardSpec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var redeemedRewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(volunteerRewardSpec);
        var redeemedRewardIds = redeemedRewards.Select(r => r.RewardId).ToList();

        // Get available rewards that haven't been redeemed and are within points budget
        var spec = new RewardSpecification(r => r.PointsRequired <= volunteer.TotalPoints && !redeemedRewardIds.Contains(r.Id));

        return await unitOfWork.Repository<Reward>().GetAllWithSpecAsync(spec);
    }

    public async Task<IEnumerable<VolunteerReward>> GetVolunteerRewards(string volunteerId)
    {
        var spec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        return await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(spec);
    }

    public async Task<Reward?> GetRewardById(int rewardId)
    {
        var reward = await unitOfWork.Repository<Reward>().GetByIdAsync(rewardId);

        if (reward == null)
            return null;
        var spec = new RewardSpecification(r => r.Id == rewardId);
        return await unitOfWork.Repository<Reward>().GetEntityByIdWithSpecAsync(spec);
    }


    public async Task<bool> CreateReward(Reward reward)
    {
        reward.CreatedAt = DateTime.UtcNow;

        await unitOfWork.Repository<Reward>().AddAsync(reward);
        await unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> UpdateReward(Reward reward)
    {
        var existingReward = await unitOfWork.Repository<Reward>().GetByIdAsync(reward.Id);
        if (existingReward == null) return false;

        existingReward.Name = reward.Name;
        existingReward.Description = reward.Description;
        existingReward.PointsRequired = reward.PointsRequired;
        existingReward.PictureUrl = reward.PictureUrl;

        unitOfWork.Repository<Reward>().Update(existingReward);
        await unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteReward(int rewardId)
    {
        var reward = await unitOfWork.Repository<Reward>().GetByIdAsync(rewardId);
        if (reward == null) return false;

        unitOfWork.Repository<Reward>().Delete(reward);
        await unitOfWork.CompleteAsync();
        return true;
    }
}