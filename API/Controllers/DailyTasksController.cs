
namespace API.Controllers;

public class DailyTasksController(IDailyTaskService dailyTaskService) : BaseApiController
{
    
    
    
    
    [HttpGet]
    public async Task<IActionResult> GetDailyTasks([FromQuery] bool completedByMe = false)
    {
        if (!completedByMe)
        {
            var tasks = await dailyTaskService.GetDailyTasksAsync(CurrentVolunteerEmail());

            return tasks.Any() ? Ok(tasks) : NoContent();
        }

        var result = await dailyTaskService.GetVolunteerCompletedTasksAsync(User.GetEmail());

        if (result.IsFailure)
            return result.ToProblem();

        return result.Value!.Any() ? Ok(result.Value) : NoContent();
    }

    
    
    
    
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDailyTask(int id)
    {
        var result = await dailyTaskService.GetDailyTaskAsync(id, CurrentVolunteerEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpPost]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> CreateDailyTask([FromForm] CreateDailyTaskForm taskDto)
    {
        var result = await dailyTaskService.CreateDailyTaskAsync(taskDto.ToRequest());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    
    [HttpPut("{id:int}")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> UpdateDailyTask(int id, [FromForm] UpdateDailyTaskForm taskDto)
    {
        var result = await dailyTaskService.UpdateDailyTaskAsync(id, taskDto.ToRequest());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpPut("{id:int}/completion")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> MakeDailyTaskComplete(int id)
    {
        var result = await dailyTaskService.CompleteDailyTaskAsync(id, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    
    
    [HttpDelete("{id:int}/completion")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> MakeDailyTaskUnComplete(int id)
    {
        var result = await dailyTaskService.UncompleteDailyTaskAsync(id, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    
    
    [HttpDelete("{id:int}")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteDailyTask(int id)
    {
        var result = await dailyTaskService.DeleteDailyTaskAsync(id);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    
    private string? CurrentVolunteerEmail()
        => User.Identity?.IsAuthenticated == true && User.IsInRole(Roles.Volunteer)
            ? User.GetEmail()
            : null;
}
