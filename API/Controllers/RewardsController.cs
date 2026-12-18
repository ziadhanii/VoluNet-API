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
    public async Task<IActionResult> GetMyPoints()
    {
        var result = await rewardService.GetVolunteerPoints(User.GetId()!);

        return result.IsSuccess
            ? Ok(new PointsResponse { Points = result.Value })
            : result.ToProblem();
    }

    [HttpGet("available")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetAvailableRewards()
    {
        var result = await rewardService.GetAvailableRewards(User.GetId()!);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("my-rewards")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetMyRewards()
    {
        var result = await rewardService.GetVolunteerRewards(User.GetId()!);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("redeem/{rewardId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> RedeemReward(int rewardId)
    {
        var result = await rewardService.RedeemReward(User.GetId()!, rewardId);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> CreateReward([FromForm] CreateRewardRequest createRewardDto)
    {
        var result = await rewardService.CreateReward(createRewardDto);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> UpdateReward(int id, [FromForm] UpdateRewardRequest updateRewardDto)
    {
        if (id != updateRewardDto.Id)
            return Result.Failure(RewardErrors.IdMismatch).ToProblem();

        var result = await rewardService.UpdateReward(updateRewardDto);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> DeleteReward(int id)
    {
        var result = await rewardService.DeleteReward(id);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
