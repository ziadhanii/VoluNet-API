using Core.Abstractions;
using Core.Abstractions.Errors;

namespace Infrastructure.Services;

public class RewardService(IUnitOfWork unitOfWork) : IRewardService
{
    public async Task<Result<int>> GetVolunteerPoints(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<int>(VolunteerErrors.NotFound);

        return Result.Success(volunteer.TotalPoints);
    }

    public async Task<Result> RedeemReward(string volunteerId, int rewardId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure(VolunteerErrors.NotFound);

        var reward = await unitOfWork.Repository<Reward>().GetByIdAsync(rewardId);
        if (reward is null)
            return Result.Failure(RewardErrors.NotFound);

        var existingRewardSpec = new VolunteerRewardSpecification(vr =>
            vr.VolunteerId == volunteerId && vr.RewardId == rewardId);
        var existingRewards = await unitOfWork.Repository<VolunteerReward>()
            .GetAllWithSpecAsync(existingRewardSpec);

        if (existingRewards.Any())
            return Result.Failure(RewardErrors.AlreadyRedeemed);

        if (volunteer.TotalPoints < reward.PointsRequired)
            return Result.Failure(RewardErrors.InsufficientPoints);

        var volunteerReward = new VolunteerReward
        {
            VolunteerId = volunteerId,
            RewardId = rewardId,
            EarnedAt = DateTime.UtcNow,
            IsRedeemed = true,
            RedeemedAt = DateTime.UtcNow
        };

        volunteer.TotalPoints -= reward.PointsRequired;

        unitOfWork.Repository<Volunteer>().Update(volunteer);
        await unitOfWork.Repository<VolunteerReward>().AddAsync(volunteerReward);
        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result<IEnumerable<Reward>>> GetAvailableRewards(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<IEnumerable<Reward>>(VolunteerErrors.NotFound);

        var volunteerRewardSpec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var redeemedRewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(volunteerRewardSpec);
        var redeemedRewardIds = redeemedRewards.Select(r => r.RewardId).ToList();

        var spec = new RewardSpecification(r => r.PointsRequired <= volunteer.TotalPoints && !redeemedRewardIds.Contains(r.Id));
        var rewards = await unitOfWork.Repository<Reward>().GetAllWithSpecAsync(spec);

        return Result.Success<IEnumerable<Reward>>(rewards);
    }

    public async Task<Result<IEnumerable<VolunteerReward>>> GetVolunteerRewards(string volunteerId)
    {
        var spec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var rewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(spec);
        return Result.Success<IEnumerable<VolunteerReward>>(rewards);
    }

    public async Task<Result<Reward>> GetRewardById(int rewardId)
    {
        var spec = new RewardSpecification(r => r.Id == rewardId);
        var reward = await unitOfWork.Repository<Reward>().GetEntityByIdWithSpecAsync(spec);
        if (reward is null)
            return Result.Failure<Reward>(RewardErrors.NotFound);

        return Result.Success(reward);
    }

    public async Task<Result> CreateReward(Reward reward)
    {
        reward.CreatedAt = DateTime.UtcNow;

        await unitOfWork.Repository<Reward>().AddAsync(reward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    public async Task<Result> UpdateReward(Reward reward)
    {
        var existingReward = await unitOfWork.Repository<Reward>().GetByIdAsync(reward.Id);
        if (existingReward is null)
            return Result.Failure(RewardErrors.NotFound);

        existingReward.Name = reward.Name;
        existingReward.Description = reward.Description;
        existingReward.PointsRequired = reward.PointsRequired;
        existingReward.PictureUrl = reward.PictureUrl;

        unitOfWork.Repository<Reward>().Update(existingReward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteReward(int rewardId)
    {
        var reward = await unitOfWork.Repository<Reward>().GetByIdAsync(rewardId);
        if (reward is null)
            return Result.Failure(RewardErrors.NotFound);

        unitOfWork.Repository<Reward>().Delete(reward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }
}
