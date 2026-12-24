
namespace API.Controllers;

[Authorize]
public class RewardsController(IRewardService rewardService) : BaseApiController
{
    [HttpGet("points")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetMyPoints()
    {
        var result = await rewardService.GetVolunteerPointsAsync(User.GetId()!);

        return result.IsSuccess
            ? Ok(new PointsResponse { Points = result.Value })
            : result.ToProblem();
    }

    [HttpGet]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetRewards([FromQuery] bool mine = false)
    {
        if (mine)
        {
            var redeemed = await rewardService.GetVolunteerRewardsAsync(User.GetId()!);

            return redeemed.IsSuccess ? Ok(redeemed.Value) : redeemed.ToProblem();
        }

        var available = await rewardService.GetAvailableRewardsAsync(User.GetId()!);

        return available.IsSuccess ? Ok(available.Value) : available.ToProblem();
    }

    [HttpPost("redeem/{rewardId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> RedeemRewardAsync(int rewardId)
    {
        var result = await rewardService.RedeemRewardAsync(User.GetId()!, rewardId);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> CreateRewardAsync([FromForm] CreateRewardForm createRewardDto)
    {
        var result = await rewardService.CreateRewardAsync(createRewardDto.ToRequest());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> UpdateRewardAsync(int id, [FromForm] UpdateRewardForm updateRewardDto)
    {
        if (id != updateRewardDto.Id)
            return Result.Failure(RewardErrors.IdMismatch).ToProblem();

        var result = await rewardService.UpdateRewardAsync(updateRewardDto.ToRequest());
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> DeleteRewardAsync(int id)
    {
        var result = await rewardService.DeleteRewardAsync(id);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
