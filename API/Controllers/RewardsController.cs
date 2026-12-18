using API.Abstractions;
using Core.DTOs.Reward;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

[Authorize]
public class RewardsController(IRewardService rewardService, IPictureService pictureService, IMapper mapper)
    : BaseApiController
{
    [HttpGet("points")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<PointsResponse>> GetMyPoints()
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PointsResponse>(AuthErrors.Unauthorized).ToProblem();

        var result = await rewardService.GetVolunteerPoints(volunteerId);
        return result.IsSuccess
            ? Ok(new PointsResponse { Points = result.Value })
            : result.ToProblem();
    }

    [HttpGet("available")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<RewardResponse>>> GetAvailableRewards()
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<IEnumerable<RewardResponse>>(AuthErrors.Unauthorized).ToProblem();

        var result = await rewardService.GetAvailableRewards(volunteerId);
        if (result.IsFailure)
            return result.ToProblem();

        var rewardDtos = mapper.Map<IEnumerable<RewardResponse>>(result.Value);
        return Ok(rewardDtos);
    }

    [HttpGet("my-rewards")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<VolunteerRewardResponse>>> GetMyRewards()
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<IEnumerable<VolunteerRewardResponse>>(AuthErrors.Unauthorized).ToProblem();

        var result = await rewardService.GetVolunteerRewards(volunteerId);
        if (result.IsFailure)
            return result.ToProblem();

        var rewardDtos = mapper.Map<IEnumerable<VolunteerRewardResponse>>(result.Value);
        return Ok(rewardDtos);
    }

    [HttpPost("redeem/{rewardId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> RedeemReward(int rewardId)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await rewardService.RedeemReward(volunteerId, rewardId);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> CreateReward([FromForm] CreateRewardRequest createRewardDto)
    {
        var reward = mapper.Map<Reward>(createRewardDto);

        if (createRewardDto.RewardImage != null)
        {
            var imageUrl = await pictureService.SavePicture(createRewardDto.RewardImage);
            if (!string.IsNullOrEmpty(imageUrl))
            {
                reward.PictureUrl = imageUrl;
            }
        }

        var result = await rewardService.CreateReward(reward);
        return HandleResult(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> UpdateReward(int id, [FromForm] UpdateRewardRequest updateRewardDto)
    {
        if (id != updateRewardDto.Id)
            return Result.Failure(RewardErrors.IdMismatch).ToProblem();

        var existingResult = await rewardService.GetRewardById(id);
        if (existingResult.IsFailure)
            return existingResult.ToProblem();

        var existingReward = existingResult.Value!;
        var reward = mapper.Map<Reward>(updateRewardDto);

        if (updateRewardDto.RewardImage != null)
        {
            var updatedImageUrl = await pictureService.UpdatePictureAsync(
                updateRewardDto.RewardImage,
                existingReward.PictureUrl
            );

            reward.PictureUrl = !string.IsNullOrEmpty(updatedImageUrl)
                ? updatedImageUrl
                : existingReward.PictureUrl;
        }
        else
        {
            reward.PictureUrl = existingReward.PictureUrl;
        }

        var result = await rewardService.UpdateReward(reward);
        return HandleResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> DeleteReward(int id)
    {
        var existingResult = await rewardService.GetRewardById(id);
        if (existingResult.IsFailure)
            return existingResult.ToProblem();

        var reward = existingResult.Value!;
        if (!string.IsNullOrEmpty(reward.PictureUrl))
        {
            await pictureService.DeletePictureAsync(reward.PictureUrl);
        }

        var result = await rewardService.DeleteReward(id);
        return HandleResult(result);
    }
}
