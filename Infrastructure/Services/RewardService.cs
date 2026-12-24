using Core.Contracts.Requests.Reward;

namespace Infrastructure.Services;

public class RewardService(
    IUnitOfWork unitOfWork,
    IImageService imageService,
    INotificationDispatcher notificationDispatcher,
    IMapper mapper) : IRewardService
{
    public async Task<Result<int>> GetVolunteerPointsAsync(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<int>(VolunteerErrors.NotFound);

        return Result.Success(volunteer.TotalPoints);
    }

    public async Task<Result> RedeemRewardAsync(string volunteerId, int rewardId)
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

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            volunteerId,
            "استبدال مكافأة",
            $"تم استبدال المكافأة: {reward.Name}. خُصم {reward.PointsRequired} من نقاطك.",
            ReceiverName: volunteer.User.FullName) { Category = NotificationCategory.Rewards });

        return Result.Success();
    }

    public async Task<Result<ListingResult>> GetRewardListingAsync(string volunteerId, bool onlyMine)
    {
        if (onlyMine)
        {
            var redeemed = await GetVolunteerRewardsAsync(volunteerId);

            return redeemed.IsSuccess
                ? Result.Success(new ListingResult(redeemed.Value!, true))
                : Result.Failure<ListingResult>(redeemed.Error);
        }

        var available = await GetAvailableRewardsAsync(volunteerId);

        return available.IsSuccess
            ? Result.Success(new ListingResult(available.Value!, true))
            : Result.Failure<ListingResult>(available.Error);
    }

    private async Task<Result<IEnumerable<RewardResponse>>> GetAvailableRewardsAsync(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<IEnumerable<RewardResponse>>(VolunteerErrors.NotFound);

        var volunteerRewardSpec = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var redeemedRewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(volunteerRewardSpec);
        var redeemedRewardIds = redeemedRewards.Select(r => r.RewardId).ToList();

        var specification = new RewardSpecification(r => r.PointsRequired <= volunteer.TotalPoints && !redeemedRewardIds.Contains(r.Id));
        var rewards = await unitOfWork.Repository<Reward>().GetAllWithSpecAsync(specification);

        return Result.Success(mapper.Map<IEnumerable<RewardResponse>>(rewards));
    }

    private async Task<Result<IEnumerable<VolunteerRewardResponse>>> GetVolunteerRewardsAsync(string volunteerId)
    {
        var specification = new VolunteerRewardSpecification(vr => vr.VolunteerId == volunteerId);
        var rewards = await unitOfWork.Repository<VolunteerReward>().GetAllWithSpecAsync(specification);
        return Result.Success(mapper.Map<IEnumerable<VolunteerRewardResponse>>(rewards));
    }

    public async Task<Result> CreateRewardAsync(CreateRewardRequest request)
    {
        var reward = mapper.Map<Reward>(request);

        if (request.RewardImage != null)
        {
            var saved = await imageService.SaveAsync(request.RewardImage);
            if (saved.IsFailure)
                return Result.Failure(saved.Error);

            reward.PictureUrl = saved.Value;
        }

        reward.CreatedAt = DateTime.UtcNow;

        await unitOfWork.Repository<Reward>().AddAsync(reward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    public async Task<Result> UpdateRewardAsync(int id, UpdateRewardRequest request)
    {
        if (id != request.Id)
            return Result.Failure(RewardErrors.IdMismatch);

        if (request.Id <= 0)
            return Result.Failure(RewardErrors.NotFound);

        var existingReward = await unitOfWork.Repository<Reward>().GetByIdAsync(request.Id);
        if (existingReward is null)
            return Result.Failure(RewardErrors.NotFound);

        var reward = mapper.Map<Reward>(request);

        if (request.RewardImage != null)
        {
            var replaced = await imageService.ReplaceAsync(request.RewardImage,
                existingReward.PictureUrl);
            if (replaced.IsFailure)
                return Result.Failure(replaced.Error);

            reward.PictureUrl = replaced.Value;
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

    public async Task<Result> DeleteRewardAsync(int rewardId)
    {
        var reward = await unitOfWork.Repository<Reward>().GetByIdAsync(rewardId);
        if (reward is null)
            return Result.Failure(RewardErrors.NotFound);

        await imageService.DeleteAsync(reward.PictureUrl);

        unitOfWork.Repository<Reward>().Delete(reward);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }
}
