using System.Linq.Expressions;
using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;
using Core.Specifications;

namespace API.Controllers;

/// <summary>
/// Controller for managing daily tasks.
/// </summary>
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
    /// <returns>A list of <see cref="DailyTaskToReturnDto"/> objects with IsCompletedByCurrentUser flag.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DailyTaskToReturnDto>>> GetDailyTasks()
    {
        const int tasksCount = 10;

        var tasks = await unitOfWork.Repository<DailyTask>().GetAllAsync();
        if (tasks.Count == 0)
            return NoContent();

        var random = new Random(DateTime.UtcNow.Date.GetHashCode());
        var randomTasks = tasks.OrderBy(_ => random.Next()).Take(tasksCount).ToList();

        var taskDtos = mapper.Map<IEnumerable<DailyTaskToReturnDto>>(randomTasks).ToList();

        if (User.Identity?.IsAuthenticated != true || !User.IsInRole(Roles.Volunteer))
            return Ok(taskDtos);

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

    private async Task<HashSet<int>> GetCompletedTaskIdsForVolunteer(string volunteerId)
    {
        var spec = new VolunteerCompletedTasksSpecification(volunteerId);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>().GetAllWithSpecAsync(spec);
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
            return Result.Failure<DailyTaskToReturnDto>(DailyTaskErrors.NotFound).ToProblem();

        var taskDto = mapper.Map<DailyTaskToReturnDto>(task);

        if (User.Identity?.IsAuthenticated == true && User.IsInRole(Roles.Volunteer))
        {
            var volunteerEmail = User.GetEmail();
            if (!string.IsNullOrEmpty(volunteerEmail))
            {
                var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
                if (volunteer != null)
                {
                    var completedTaskIds = await GetCompletedTaskIdsForVolunteer(volunteer.Id);
                    taskDto.IsCompletedByCurrentUser = completedTaskIds.Contains(id);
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
            return Result.Failure(DailyTaskErrors.NotFound).ToProblem();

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
        var lookupResult = await GetVolunteerAndTaskAsync(id);
        if (lookupResult.IsFailure)
            return lookupResult.ToProblem();

        var (volunteer, task) = lookupResult.Value;

        Expression<Func<VolunteerDailyTask, bool>> predicate =
            vdt => vdt.VolunteerId == volunteer.Id && vdt.DailyTaskId == id;

        var existingRecord = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetFirstOrDefaultAsync(predicate);

        if (existingRecord != null && existingRecord.IsCompleted)
            return Result.Failure(DailyTaskErrors.AlreadyCompleted).ToProblem();

        if (existingRecord == null)
        {
            var volunteerDailyTask = new VolunteerDailyTask
            {
                VolunteerId = volunteer.Id,
                Volunteer = volunteer,
                DailyTaskId = id,
                DailyTask = task,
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

        volunteer.TotalVolunteerHours += task.Hours;
        volunteer.TotalPoints += task.Hours;
        volunteer.HoursForDailyTasks = (volunteer.HoursForDailyTasks ?? 0) + task.Hours;

        var result = await volunteerManager.UpdateAsync(volunteer);
        if (!result.Succeeded)
            return Result.Failure(DailyTaskErrors.UpdateHoursFailed).ToProblem();

        await unitOfWork.CompleteAsync();
        return HandleResult(Result.Success());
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
        var lookupResult = await GetVolunteerAndTaskAsync(id);
        if (lookupResult.IsFailure)
            return lookupResult.ToProblem();

        var (volunteer, task) = lookupResult.Value;

        Expression<Func<VolunteerDailyTask, bool>> predicate =
            vdt => vdt.VolunteerId == volunteer.Id && vdt.DailyTaskId == id;

        var volunteerTask = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetFirstOrDefaultAsync(predicate);

        if (volunteerTask == null || !volunteerTask.IsCompleted)
            return Result.Failure(DailyTaskErrors.NotCompleted).ToProblem();

        volunteerTask.IsCompleted = false;
        volunteerTask.CompletedAt = null;
        unitOfWork.Repository<VolunteerDailyTask>().Update(volunteerTask);

        volunteer.TotalVolunteerHours = Math.Max(0, volunteer.TotalVolunteerHours - task.Hours);
        if (volunteer.HoursForDailyTasks.HasValue)
            volunteer.HoursForDailyTasks = Math.Max(0, volunteer.HoursForDailyTasks.Value - task.Hours);

        var result = await volunteerManager.UpdateAsync(volunteer);
        if (!result.Succeeded)
            return Result.Failure(DailyTaskErrors.UpdateHoursFailed).ToProblem();

        await unitOfWork.CompleteAsync();
        return HandleResult(Result.Success());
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
            return Result.Failure(DailyTaskErrors.NotFound).ToProblem();

        if (!string.IsNullOrEmpty(task.PictureUrl))
        {
            var isDeleted = await pictureService.DeletePictureAsync(task.PictureUrl);
            if (!isDeleted)
                return Result.Failure(DailyTaskErrors.DeletePictureFailed).ToProblem();
        }

        var volunteerTaskSpec = new VolunteerDailyTaskWithTaskIdSpecification(id);
        var volunteerTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(volunteerTaskSpec);

        foreach (var vdt in volunteerTasks)
        {
            unitOfWork.Repository<VolunteerDailyTask>().Delete(vdt);
        }

        unitOfWork.Repository<DailyTask>().Delete(task);
        await unitOfWork.CompleteAsync();
        return HandleResult(Result.Success());
    }

    /// <summary>
    /// Gets all tasks completed by a specific volunteer.
    /// </summary>
    /// <returns>List of tasks completed by the volunteer.</returns>
    [HttpGet("volunteer-completed-tasks")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<IEnumerable<DailyTaskToReturnDto>>> GetVolunteerCompletedTasks()
    {
        var volunteerEmail = User.GetEmail();
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure<IEnumerable<DailyTaskToReturnDto>>(AuthErrors.Unauthorized).ToProblem();

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure<IEnumerable<DailyTaskToReturnDto>>(VolunteerErrors.NotFound).ToProblem();

        var spec = new VolunteerDailyTaskWithDailyTaskSpecification(volunteer.Id, true);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(spec);

        if (!completedTasks.Any())
            return NoContent();

        var tasks = completedTasks.Select(vdt => vdt.DailyTask).ToList();
        var taskDtos = mapper.Map<IEnumerable<DailyTaskToReturnDto>>(tasks).ToList();

        foreach (var task in taskDtos)
        {
            task.IsCompletedByCurrentUser = true;
        }

        return Ok(taskDtos);
    }

    private async Task<Result<(Volunteer Volunteer, DailyTask Task)>> GetVolunteerAndTaskAsync(int taskId)
    {
        var volunteerEmail = User.GetEmail();
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure<(Volunteer, DailyTask)>(AuthErrors.Unauthorized);

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure<(Volunteer, DailyTask)>(VolunteerErrors.NotFound);

        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(taskId);
        if (task == null)
            return Result.Failure<(Volunteer, DailyTask)>(DailyTaskErrors.NotFound);

        return Result.Success((volunteer, task));
    }
}
