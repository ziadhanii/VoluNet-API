using Core.Common;
using Core.DTOs.Reward;
using Core.Errors;
using Core.Interfaces;
using MapsterMapper;

namespace Infrastructure.Services;

public class RewardService(IUnitOfWork unitOfWork, IPictureService pictureService, IMapper mapper) : IRewardService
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

    public async Task<Result<IEnumerable<RewardResponse>>> GetAvailableRewards(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<IEnumerable<RewardResponse>>(VolunteerErrors.NotFound);

        var volunteerRewardSpec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var redeemedRewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(volunteerRewardSpec);
        var redeemedRewardIds = redeemedRewards.Select(r => r.RewardId).ToList();

        var spec = new RewardSpecification(r => r.PointsRequired <= volunteer.TotalPoints && !redeemedRewardIds.Contains(r.Id));
        var rewards = await unitOfWork.Repository<Reward>().GetAllWithSpecAsync(spec);

        return Result.Success(mapper.Map<IEnumerable<RewardResponse>>(rewards));
    }

    public async Task<Result<IEnumerable<VolunteerRewardResponse>>> GetVolunteerRewards(string volunteerId)
    {
        var spec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var rewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(spec);
        return Result.Success(mapper.Map<IEnumerable<VolunteerRewardResponse>>(rewards));
    }

    public async Task<Result> CreateReward(CreateRewardRequest request)
    {
        var reward = mapper.Map<Reward>(request);

        if (request.RewardImage != null)
        {
            var imageUrl = await pictureService.SavePicture(request.RewardImage);
            if (!string.IsNullOrEmpty(imageUrl))
                reward.PictureUrl = imageUrl;
        }

        reward.CreatedAt = DateTime.UtcNow;

        await unitOfWork.Repository<Reward>().AddAsync(reward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    public async Task<Result> UpdateReward(UpdateRewardRequest request)
    {
        if (request.Id <= 0)
            return Result.Failure(RewardErrors.NotFound);

        var existingReward = await unitOfWork.Repository<Reward>().GetByIdAsync(request.Id);
        if (existingReward is null)
            return Result.Failure(RewardErrors.NotFound);

        var reward = mapper.Map<Reward>(request);

        if (request.RewardImage != null)
        {
            var updatedImageUrl = await pictureService.UpdatePictureAsync(request.RewardImage,
                existingReward.PictureUrl);

            reward.PictureUrl = !string.IsNullOrEmpty(updatedImageUrl)
                ? updatedImageUrl
                : existingReward.PictureUrl;
        }
        else
        {
            reward.PictureUrl = existingReward.PictureUrl;
        }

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

        if (!string.IsNullOrEmpty(reward.PictureUrl))
            await pictureService.DeletePictureAsync(reward.PictureUrl);

        unitOfWork.Repository<Reward>().Delete(reward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }
}
