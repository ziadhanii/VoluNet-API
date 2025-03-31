using API.Helpers.Cache;

namespace API.Controllers;

/// <summary>
/// Controller for managing daily tasks.
/// </summary>
/// <param name="unitOfWork">Unit of Work for data operations.</param>
/// <param name="mapper">Mapper for object transformations.</param>
/// <param name="volunteerManager">UserManager for volunteer management.</param>
/// <param name="pictureService">Service for managing task pictures.</param>
public class DailyTasksController(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    UserManager<Volunteer> volunteerManager,
    IPictureService pictureService)
    : BaseApiController
{
    /// <summary>
    /// Retrieves a random list of daily tasks.
    /// </summary>
    /// <returns>A list of <see cref="DailyTaskToReturnDto"/> objects.</returns>
    [HttpGet]
    [Cache(86400)]
    public async Task<ActionResult<IEnumerable<DailyTaskToReturnDto>>> GetDailyTasks()
    {
        const int tasksCount = 10;

        var tasks = await unitOfWork.Repository<DailyTask>().GetAllAsync();

        if (tasks == null || tasks.Count == 0)
            return NoContent();

        var random = new Random(DateTime.UtcNow.Date.GetHashCode());
        var randomTasks = tasks.OrderBy(_ => random.Next()).Take(tasksCount).ToList();

        return Ok(mapper.Map<IEnumerable<DailyTaskToReturnDto>>(randomTasks));
    }


    /// <summary>
    /// Retrieves a specific daily task by ID.
    /// </summary>
    /// <param name="id">The ID of the task.</param>
    /// <returns>The requested <see cref="DailyTaskToReturnDto"/> object.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DailyTaskToReturnDto>> GetDailyTask(int id)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);

        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        var taskDto = mapper.Map<DailyTaskToReturnDto>(task);
        return Ok(taskDto);
    }

    /// <summary>
    /// Creates a new daily task.
    /// </summary>
    /// <param name="taskDto">The DTO containing task creation data.</param>
    /// <returns>The created <see cref="DailyTaskToReturnDto"/> object.</returns>
    [HttpPost]
    [InvalidateCache("DailyTasks")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> CreateDailyTask([FromForm] CreateDailyTaskDto taskDto)
    {
        if (taskDto.Hours <= 0)
            return BadRequest(new ApiResponse(400, "Hours must be greater than zero."));

        var task = mapper.Map<DailyTask>(taskDto);

        if (taskDto.TaskPicture != null)
            task.PictureUrl = await pictureService.SavePicture(taskDto.TaskPicture);

        await unitOfWork.Repository<DailyTask>().AddAsync(task);
        await unitOfWork.CompleteAsync();

        var returnDto = mapper.Map<DailyTaskToReturnDto>(task);
        return Ok(returnDto);
    }

    /// <summary>
    /// Updates an existing daily task.
    /// </summary>
    /// <param name="id">The ID of the task to update.</param>
    /// <param name="taskDto">The DTO containing updated task data.</param>
    /// <returns>The updated <see cref="DailyTaskToReturnDto"/> object.</returns>
    [HttpPut("{id:int}")]
    [InvalidateCache("DailyTasks")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> UpdateDailyTask(int id, [FromForm] UpdateDailyTaskDto taskDto)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        if (taskDto.Hours <= 0)
            return BadRequest(new ApiResponse(400, "Hours must be greater than zero."));

        mapper.Map(taskDto, task);

        if (taskDto.TaskPicture != null)
            task.PictureUrl = await pictureService.UpdatePictureAsync(taskDto.TaskPicture, task.PictureUrl);

        unitOfWork.Repository<DailyTask>().Update(task);
        await unitOfWork.CompleteAsync();

        var taskDtoResult = mapper.Map<DailyTaskToReturnDto>(task);
        return Ok(taskDtoResult);
    }

    /// <summary>
    /// Marks a daily task as complete for a logged-in volunteer.
    /// </summary>
    /// <param name="id">The ID of the task to complete.</param>
    /// <returns>A success message upon completion.</returns>
    [HttpPut("complete/{id:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> MakeDailyTaskComplete(int id)
    {
        var volunteerEmail = User.FindFirstValue("Email");

        if (string.IsNullOrEmpty(volunteerEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to complete this task."));

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer account not found."));

        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        if (task.IsCompleted)
            return BadRequest(new ApiResponse(400, "This task is already marked as completed."));

        task.IsCompleted = true;
        volunteer.VolunteerHours += task.Hours;

        unitOfWork.Repository<DailyTask>().Update(task);
        var result = await volunteerManager.UpdateAsync(volunteer);

        if (!result.Succeeded)
            return BadRequest(new ApiResponse(400, "Error updating volunteer hours."));

        await unitOfWork.CompleteAsync();

        return Ok(new ApiResponse(200, "Task completed successfully."));
    }

    /// <summary>
    /// Marks a daily task as incomplete for a logged-in volunteer.
    /// </summary>
    /// <param name="id">The ID of the task to mark as incomplete.</param>
    /// <returns>A success message upon completion.</returns>
    [HttpPut("uncomplete/{id:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> MakeDailyTaskUnComplete(int id)
    {
        var volunteerEmail = User.GetEmail();

        if (string.IsNullOrEmpty(volunteerEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to uncomplete this task."));

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer account not found."));

        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        if (!task.IsCompleted)
            return BadRequest(new ApiResponse(400, "This task is not marked as completed."));

        task.IsCompleted = false;
        volunteer.VolunteerHours -= task.Hours;

        if (volunteer.VolunteerHours < 0)
            volunteer.VolunteerHours = 0;

        unitOfWork.Repository<DailyTask>().Update(task);
        var result = await volunteerManager.UpdateAsync(volunteer);

        if (!result.Succeeded)
            return BadRequest(new ApiResponse(400, "Error updating volunteer hours."));

        await unitOfWork.CompleteAsync();

        return Ok(new ApiResponse(200, "Task marked as incomplete successfully."));
    }
    
    /// <summary>
    /// Deletes a daily task.
    /// </summary>
    /// <param name="id">The ID of the task to delete.</param>
    /// <returns>A success message upon deletion.</returns>
    [HttpDelete("{id:int}")]
    [InvalidateCache("DailyTasks")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> DeleteDailyTask(int id)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        if (!string.IsNullOrEmpty(task.PictureUrl))
        {
            var isDeleted = await pictureService.DeletePictureAsync(task.PictureUrl);
            if (!isDeleted)
            {
                return StatusCode(500, new ApiResponse(500, "Error deleting task picture."));
            }
        }

        unitOfWork.Repository<DailyTask>().Delete(task);
        await unitOfWork.CompleteAsync();
        return Ok(new ApiResponse(200, "Task deleted successfully."));
    }
}