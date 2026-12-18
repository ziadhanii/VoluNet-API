using API.Abstractions;
using Core.DTOs.Reward;
using Core.Errors;

namespace API.Controllers;

[Authorize]
public class RewardsController(IRewardService rewardService) : BaseApiController
{
    [HttpGet("points")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<PointsResponse>> GetMyPoints()
    {
        var result = await rewardService.GetVolunteerPoints(User.GetId()!);

        return result.IsSuccess
            ? Ok(new PointsResponse { Points = result.Value })
            : result.ToProblem();
    }

    [HttpGet("available")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<RewardResponse>>> GetAvailableRewards()
        => HandleResult(await rewardService.GetAvailableRewards(User.GetId()!));

    [HttpGet("my-rewards")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<VolunteerRewardResponse>>> GetMyRewards()
        => HandleResult(await rewardService.GetVolunteerRewards(User.GetId()!));

    [HttpPost("redeem/{rewardId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> RedeemReward(int rewardId)
        => HandleResult(await rewardService.RedeemReward(User.GetId()!, rewardId));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> CreateReward([FromForm] CreateRewardRequest createRewardDto)
        => HandleResult(await rewardService.CreateReward(createRewardDto));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> UpdateReward(int id, [FromForm] UpdateRewardRequest updateRewardDto)
    {
        if (id != updateRewardDto.Id)
            return HandleResult(Result.Failure(RewardErrors.IdMismatch));

        return HandleResult(await rewardService.UpdateReward(updateRewardDto));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult> DeleteReward(int id)
        => HandleResult(await rewardService.DeleteReward(id));
}
