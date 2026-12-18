using API.Abstractions;
using Core.DTOs.DailyTask;

namespace API.Controllers;

/// <summary>
/// Controller for managing daily tasks.
/// </summary>
public class DailyTasksController(IDailyTaskService dailyTaskService) : BaseApiController
{
    /// <summary>
    /// Retrieves a random list of daily tasks.
    /// </summary>
    /// <returns>A list of <see cref="DailyTaskResponse"/> objects with IsCompletedByCurrentUser flag.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DailyTaskResponse>>> GetDailyTasks()
    {
        var tasks = await dailyTaskService.GetDailyTasksAsync(CurrentVolunteerEmail());

        return tasks.Any() ? Ok(tasks) : NoContent();
    }

    /// <summary>
    /// Retrieves a specific daily task by ID.
    /// </summary>
    /// <param name="id">The ID of the task.</param>
    /// <returns>The requested <see cref="DailyTaskResponse"/> object with IsCompletedByCurrentUser flag.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DailyTaskResponse>> GetDailyTask(int id)
        => HandleResult(await dailyTaskService.GetDailyTaskAsync(id, CurrentVolunteerEmail()));

    /// <summary>
    /// Creates a new daily task.
    /// </summary>
    /// <param name="taskDto">The DTO containing task creation data.</param>
    /// <returns>The created <see cref="DailyTaskResponse"/> object.</returns>
    [HttpPost]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DailyTaskResponse>> CreateDailyTask([FromForm] CreateDailyTaskRequest taskDto)
        => HandleResult(await dailyTaskService.CreateDailyTaskAsync(taskDto));

    /// <summary>
    /// Updates an existing daily task.
    /// </summary>
    /// <param name="id">The ID of the task to update.</param>
    /// <param name="taskDto">The DTO containing updated task data.</param>
    /// <returns>The updated <see cref="DailyTaskResponse"/> object.</returns>
    [HttpPut("{id:int}")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DailyTaskResponse>> UpdateDailyTask(int id, [FromForm] UpdateDailyTaskRequest taskDto)
        => HandleResult(await dailyTaskService.UpdateDailyTaskAsync(id, taskDto));

    /// <summary>
    /// Marks a daily task as complete for a logged-in volunteer.
    /// </summary>
    /// <param name="id">The ID of the task to complete.</param>
    /// <returns>A success message upon completion.</returns>
    [HttpPut("complete/{id:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> MakeDailyTaskComplete(int id)
        => HandleResult(await dailyTaskService.CompleteDailyTaskAsync(id, User.GetEmail()));

    /// <summary>
    /// Marks a daily task as incomplete for a logged-in volunteer.
    /// </summary>
    /// <param name="id">The ID of the task to mark as incomplete.</param>
    /// <returns>A success message upon completion.</returns>
    [HttpPut("uncomplete/{id:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> MakeDailyTaskUnComplete(int id)
        => HandleResult(await dailyTaskService.UncompleteDailyTaskAsync(id, User.GetEmail()));

    /// <summary>
    /// Deletes a daily task.
    /// </summary>
    /// <param name="id">The ID of the task to delete.</param>
    /// <returns>A success message upon deletion.</returns>
    [HttpDelete("{id:int}")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> DeleteDailyTask(int id)
        => HandleResult(await dailyTaskService.DeleteDailyTaskAsync(id));

    /// <summary>
    /// Gets all tasks completed by a specific volunteer.
    /// </summary>
    /// <returns>List of tasks completed by the volunteer.</returns>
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
