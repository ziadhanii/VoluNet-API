using API.Abstractions;
using Core.DTOs.DailyTask;

namespace API.Controllers;

public class DailyTasksController(IDailyTaskService dailyTaskService) : BaseApiController
{
    
    
    
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DailyTaskResponse>>> GetDailyTasks()
    {
        var tasks = await dailyTaskService.GetDailyTasksAsync(CurrentVolunteerEmail());

        return tasks.Any() ? Ok(tasks) : NoContent();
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
    public async Task<IActionResult> CreateDailyTask([FromForm] CreateDailyTaskRequest taskDto)
    {
        var result = await dailyTaskService.CreateDailyTaskAsync(taskDto);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    
    [HttpPut("{id:int}")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> UpdateDailyTask(int id, [FromForm] UpdateDailyTaskRequest taskDto)
    {
        var result = await dailyTaskService.UpdateDailyTaskAsync(id, taskDto);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpPut("complete/{id:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> MakeDailyTaskComplete(int id)
    {
        var result = await dailyTaskService.CompleteDailyTaskAsync(id, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    
    
    [HttpPut("uncomplete/{id:int}")]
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

    
    
    
    
    [HttpGet("volunteer-completed-tasks")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<DailyTaskResponse>>> GetVolunteerCompletedTasks()
    {
        var result = await dailyTaskService.GetVolunteerCompletedTasksAsync(User.GetEmail());

        if (result.IsFailure)
            return result.ToProblem();

        return result.Value!.Any() ? Ok(result.Value) : NoContent();
    }

    private string? CurrentVolunteerEmail()
        => User.Identity?.IsAuthenticated == true && User.IsInRole(Roles.Volunteer)
            ? User.GetEmail()
            : null;
}
