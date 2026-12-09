using System.Linq.Expressions;
using Core.Specifications;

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
{    /// <summary>
    /// Retrieves a random list of daily tasks.
    /// </summary>
    /// <returns>A list of <see cref="DailyTaskToReturnDto"/> objects with IsCompletedByCurrentUser flag.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DailyTaskToReturnDto>>> GetDailyTasks()
    {
        const int tasksCount = 10;

        var tasks = await unitOfWork.Repository<DailyTask>().GetAllAsync();

        if (tasks == null || tasks.Count == 0)
            return NoContent();

        var random = new Random(DateTime.UtcNow.Date.GetHashCode());
        var randomTasks = tasks.OrderBy(_ => random.Next()).Take(tasksCount).ToList();
        
        var taskDtos = mapper.Map<IEnumerable<DailyTaskToReturnDto>>(randomTasks).ToList();
        
        // If user is authenticated, check if tasks are completed by current user
        if (User.Identity?.IsAuthenticated != true || !User.IsInRole(Roles.Volunteer)) return Ok(taskDtos);
        var volunteerEmail = User.GetEmail();
        
        if (string.IsNullOrEmpty(volunteerEmail))
            return Ok(taskDtos);
        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        
        if (volunteer == null)
            return Ok(taskDtos);

        var completedTaskIds = await GetCompletedTaskIdsForVolunteer(volunteer.Id);
                    

        foreach (var taskDto in taskDtos)
        {
            taskDto.IsCompletedByCurrentUser = completedTaskIds.Contains(taskDto.Id);
        }

        return Ok(taskDtos);
    }
    
    // Helper method to get completed task IDs for a volunteer
    private async Task<HashSet<int>> GetCompletedTaskIdsForVolunteer(string volunteerId)
    {
        var spec = new VolunteerCompletedTasksSpecification(volunteerId);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(spec);
            
        return completedTasks.Select(vdt => vdt.DailyTaskId).ToHashSet();
    }
    /// <summary>
    /// Retrieves a specific daily task by ID.
    /// </summary>
    /// <param name="id">The ID of the task.</param>
    /// <returns>The requested <see cref="DailyTaskToReturnDto"/> object with IsCompletedByCurrentUser flag.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DailyTaskToReturnDto>> GetDailyTask(int id)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);

        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        var taskDto = mapper.Map<DailyTaskToReturnDto>(task);
        
        // If user is authenticated, check if task is completed by current user
        if (User.Identity?.IsAuthenticated == true && User.IsInRole(Roles.Volunteer))
        {
            var volunteerEmail = User.GetEmail();
            if (!string.IsNullOrEmpty(volunteerEmail))
            {
                var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
                if (volunteer != null)
                {
                    // Check if this task is completed by the volunteer
                    var spec = new VolunteerCompletedTasksSpecification(volunteer.Id);
                    var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>()
                        .GetAllWithSpecAsync(spec);
                    
                    taskDto.IsCompletedByCurrentUser = completedTasks.Any(vdt => vdt.DailyTaskId == id);
                }
            }
        }
        
        return Ok(taskDto);
    }

    /// <summary>
    /// Creates a new daily task.
    /// </summary>
    /// <param name="taskDto">The DTO containing task creation data.</param>
    /// <returns>The created <see cref="DailyTaskToReturnDto"/> object.</returns>
    [HttpPost]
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
        var volunteerEmail = User.GetEmail();

        if (string.IsNullOrEmpty(volunteerEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to complete this task."));

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer account not found."));

        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return NotFound(new ApiResponse(404, "Task not found."));

        // Check if the volunteer has already completed this task
        Expression<Func<VolunteerDailyTask, bool>> predicate =
            vdt => vdt.VolunteerId == volunteer.Id && vdt.DailyTaskId == id;

        var existingRecord = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetFirstOrDefaultAsync(predicate);

        if (existingRecord != null && existingRecord.IsCompleted)
            return BadRequest(new ApiResponse(400, "This task is already marked as completed."));

        // Create a new record or update existing one
        if (existingRecord == null)
        {
            // Note: EF Core will populate the navigation properties during SaveChanges
            var volunteerDailyTask = new VolunteerDailyTask
            {
                VolunteerId = volunteer.Id,
                Volunteer = volunteer, // Add reference to volunteer
                DailyTaskId = id,
                DailyTask = task, // Add reference to task
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow
            };

            await unitOfWork.Repository<VolunteerDailyTask>().AddAsync(volunteerDailyTask);
        }
        else
        {
            existingRecord.IsCompleted = true;
            existingRecord.CompletedAt = DateTime.UtcNow;
            unitOfWork.Repository<VolunteerDailyTask>().Update(existingRecord);
        }

        // Update volunteer's total hours
        volunteer.TotalVolunteerHours += task.Hours;
        volunteer.TotalPoints += task.Hours;
        if (volunteer.HoursForDailyTasks.HasValue)
        {
            volunteer.HoursForDailyTasks += task.Hours;
            volunteer.TotalPoints += task.Hours;
        }
        else
        {
            volunteer.HoursForDailyTasks = task.Hours;
            volunteer.TotalPoints = task.Hours;
        }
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

        // Find the volunteer-task relationship
        Expression<Func<VolunteerDailyTask, bool>> predicate =
            vdt => vdt.VolunteerId == volunteer.Id && vdt.DailyTaskId == id;

        var volunteerTask = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetFirstOrDefaultAsync(predicate);

        if (volunteerTask == null || !volunteerTask.IsCompleted)
            return BadRequest(new ApiResponse(400, "This task is not marked as completed by you."));

        // Update the relationship
        volunteerTask.IsCompleted = false;
        volunteerTask.CompletedAt = null;
        unitOfWork.Repository<VolunteerDailyTask>().Update(volunteerTask);

        // Update volunteer's total hours
        volunteer.TotalVolunteerHours -= task.Hours;
        if (volunteer.HoursForDailyTasks.HasValue)
        {
            volunteer.HoursForDailyTasks -= task.Hours;
            if (volunteer.HoursForDailyTasks < 0)
                volunteer.HoursForDailyTasks = 0;
        }

        if (volunteer.TotalVolunteerHours < 0)
            volunteer.TotalVolunteerHours = 0;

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

        // Also delete any volunteer task relationships
        // Create a specification for volunteer tasks with this daily task id
        var volunteerTaskSpec = new VolunteerDailyTaskWithTaskIdSpecification(id);
        var volunteerTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(volunteerTaskSpec);

        foreach (var vdt in volunteerTasks)
        {
            unitOfWork.Repository<VolunteerDailyTask>().Delete(vdt);
        }

        unitOfWork.Repository<DailyTask>().Delete(task);
        await unitOfWork.CompleteAsync();
        return Ok(new ApiResponse(200, "Task deleted successfully."));
    }    /// <summary>
    /// Gets all tasks completed by a specific volunteer
    /// </summary>
    /// <returns>List of tasks completed by the volunteer</returns>
    [HttpGet("volunteer-completed-tasks")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<DailyTaskToReturnDto>>> GetVolunteerCompletedTasks()
    {
        var volunteerEmail = User.GetEmail();

        if (string.IsNullOrEmpty(volunteerEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to view completed tasks."));

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer account not found."));

        // Get all tasks completed by the volunteer
        var spec = new VolunteerDailyTaskWithDailyTaskSpecification(volunteer.Id, true);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(spec);

        if (!completedTasks.Any())
            return NoContent();

        // Extract the DailyTask objects and map them
        var tasks = completedTasks.Select(vdt => vdt.DailyTask).ToList();
        var taskDtos = mapper.Map<IEnumerable<DailyTaskToReturnDto>>(tasks).ToList();
        
        // Set IsCompletedByCurrentUser to true for all tasks since they are all completed by current user
        foreach (var task in taskDtos)
        {
            task.IsCompletedByCurrentUser = true;
        }
        
        return Ok(taskDtos);
    }
}