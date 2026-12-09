
using API.DTOs.Reward;


namespace API.Controllers;

[Authorize]
public class RewardsController(IRewardService rewardService, IPictureService pictureService, IMapper mapper)
    : BaseApiController
{
    [HttpGet("points")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<PointsDto>> GetMyPoints()
    {
        var points = await rewardService.GetVolunteerPoints(User.GetId());
        return Ok(new PointsDto { Points = points });
    }

    [HttpGet("available")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<RewardDto>>> GetAvailableRewards()
    {
        var volunteerId = User.GetId();
        var rewards = await rewardService.GetAvailableRewards(volunteerId);
        var rewardDtos = mapper.Map<IEnumerable<RewardDto>>(rewards);
        return Ok(rewardDtos);
    }

    [HttpGet("my-rewards")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<VolunteerRewardDto>>> GetMyRewards()
    {
        var volunteerId = User.GetId();
        var rewards = await rewardService.GetVolunteerRewards(volunteerId);
        var rewardDtos = mapper.Map<IEnumerable<VolunteerRewardDto>>(rewards);
        return Ok(rewardDtos);
    }

    [HttpPost("redeem/{rewardId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> RedeemReward(int rewardId)
    {
        var volunteerId = User.GetId();
        var result = await rewardService.RedeemReward(volunteerId, rewardId);

        if (!result)
            return BadRequest(new ApiResponse(400, "Unable to redeem reward. Please check your points balance."));

        return Ok(new ApiResponse(200, "Reward redeemed successfully!"));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> CreateReward([FromForm] CreateRewardDto createRewardDto)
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

        if (!result)
            return BadRequest(new ApiResponse(400, "Unable to create reward."));

        return Ok(new ApiResponse(200, "Reward created successfully!"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> UpdateReward(int id, [FromForm] UpdateRewardDto updateRewardDto)
    {
        if (id != updateRewardDto.Id)
            return BadRequest(new ApiResponse(400, "Reward ID mismatch."));

        // Get existing reward to keep the current image if no new one is provided
        var existingReward = await rewardService.GetRewardById(id);
        if (existingReward == null)
            return NotFound(new ApiResponse(404, "Reward not found."));

        var reward = mapper.Map<Reward>(updateRewardDto);

        // Handle image update
        if (updateRewardDto.RewardImage != null)
        {
            var updatedImageUrl = await pictureService.UpdatePictureAsync(
                updateRewardDto.RewardImage,
                existingReward.PictureUrl
            );

            if (!string.IsNullOrEmpty(updatedImageUrl))
            {
                reward.PictureUrl = updatedImageUrl;
            }
            else
            {
                // Keep existing image if update failed
                reward.PictureUrl = existingReward.PictureUrl;
            }
        }
        else
        {
            // Keep the existing image
            reward.PictureUrl = existingReward.PictureUrl;
        }

        var result = await rewardService.UpdateReward(reward);

        if (!result)
            return BadRequest(new ApiResponse(400, "Unable to update reward."));

        return Ok(new ApiResponse(200, "Reward updated successfully!"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> DeleteReward(int id)
    {
        // Get the reward to delete its image
        var reward = await rewardService.GetRewardById(id);
        if (reward != null && !string.IsNullOrEmpty(reward.PictureUrl))
        {
            await pictureService.DeletePictureAsync(reward.PictureUrl);
        }

        var result = await rewardService.DeleteReward(id);

        if (!result)
            return BadRequest(new ApiResponse(400, "Unable to delete reward."));

        return Ok(new ApiResponse(200, "Reward deleted successfully!"));
    }
}