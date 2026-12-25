using Core.Contracts.Requests.DailyTask;

namespace Infrastructure.Services;

public class DailyTaskService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    UserManager<AppUser> userManager,
    IImageService imageService,
    INotificationDispatcher notificationDispatcher)
    : IDailyTaskService
{
    public async Task<Result<IEnumerable<DailyTaskResponse>>> GetDailyTasksAsync(bool completedByMe, string? email,
        bool isVolunteer)
    {
        return completedByMe
            ? await GetVolunteerCompletedTasksAsync(email)
            : await GetAvailableDailyTasksAsync(isVolunteer ? email : null);
    }

    private async Task<Result<IEnumerable<DailyTaskResponse>>> GetAvailableDailyTasksAsync(string? volunteerEmail)
    {
        const int tasksCount = 10;

        var tasks = await unitOfWork.Repository<DailyTask>().GetAllAsync();
        if (tasks.Count == 0)
            return Result.Success(Enumerable.Empty<DailyTaskResponse>());

        var random = new Random(DateTime.UtcNow.Date.GetHashCode());
        var randomTasks = tasks.OrderBy(_ => random.Next()).Take(tasksCount).ToList();

        var taskDtos = mapper.Map<IEnumerable<DailyTaskResponse>>(randomTasks).ToList();

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Success<IEnumerable<DailyTaskResponse>>(taskDtos);

        var completedTaskIds = await GetCompletedTaskIdsForVolunteer(volunteer.Id);
        foreach (var taskDto in taskDtos)
        {
            taskDto.IsCompletedByCurrentUser = completedTaskIds.Contains(taskDto.Id);
        }

        return Result.Success<IEnumerable<DailyTaskResponse>>(taskDtos);
    }

    public async Task<Result<DailyTaskResponse>> GetDailyTaskAsync(int id, string? volunteerEmail)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return Result.Failure<DailyTaskResponse>(DailyTaskErrors.NotFound);

        var taskDto = mapper.Map<DailyTaskResponse>(task);

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer != null)
        {
            var completedTaskIds = await GetCompletedTaskIdsForVolunteer(volunteer.Id);
            taskDto.IsCompletedByCurrentUser = completedTaskIds.Contains(id);
        }

        return Result.Success(taskDto);
    }

    public async Task<Result<DailyTaskResponse>> CreateDailyTaskAsync(CreateDailyTaskRequest request)
    {
        var created = DailyTask.Create(new DailyTaskDetails(request.Title, request.Description, request.Hours,
            request.Instructions, request.Benefits, request.Location));

        if (created.IsFailure)
            return Result.Failure<DailyTaskResponse>(created.Error);

        var task = created.Value!;

        if (request.TaskPicture != null)
        {
            var saved = await imageService.SaveAsync(request.TaskPicture);
            if (saved.IsFailure)
                return Result.Failure<DailyTaskResponse>(saved.Error);

            task.ChangePicture(saved.Value);
        }

        await unitOfWork.Repository<DailyTask>().AddAsync(task);
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<DailyTaskResponse>(task));
    }

    public async Task<Result<DailyTaskResponse>> UpdateDailyTaskAsync(int id, UpdateDailyTaskRequest request)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return Result.Failure<DailyTaskResponse>(DailyTaskErrors.NotFound);

        var updated = task.Update(new DailyTaskChanges(request.Title, request.Description, request.Hours,
            request.Instructions, request.Benefits, request.Location));

        if (updated.IsFailure)
            return Result.Failure<DailyTaskResponse>(updated.Error);

        if (request.TaskPicture != null)
        {
            var replaced = await imageService.ReplaceAsync(request.TaskPicture, task.PictureUrl);
            if (replaced.IsFailure)
                return Result.Failure<DailyTaskResponse>(replaced.Error);

            task.ChangePicture(replaced.Value);
        }

        unitOfWork.Repository<DailyTask>().Update(task);
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<DailyTaskResponse>(task));
    }

    public async Task<Result> CompleteDailyTaskAsync(int id, string? volunteerEmail)
    {
        var lookupResult = await GetVolunteerAndTaskAsync(id, volunteerEmail);
        if (lookupResult.IsFailure)
            return Result.Failure(lookupResult.Error);

        var (volunteer, task) = lookupResult.Value;

        var existingRecord = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetEntityByIdWithSpecAsync(
                new VolunteerDailyTaskByVolunteerAndTaskSpecification(volunteer.Id, id));

        if (existingRecord != null && existingRecord.IsCompleted)
            return Result.Failure(DailyTaskErrors.AlreadyCompleted);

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

        volunteer.CreditDailyTaskHours(task.Hours);

        task.Raise(new DailyTaskCompletedEvent(volunteer.Id, volunteer.User.FullName, task.Title, task.Hours));

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result> UncompleteDailyTaskAsync(int id, string? volunteerEmail)
    {
        var lookupResult = await GetVolunteerAndTaskAsync(id, volunteerEmail);
        if (lookupResult.IsFailure)
            return Result.Failure(lookupResult.Error);

        var (volunteer, task) = lookupResult.Value;

        var volunteerTask = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetEntityByIdWithSpecAsync(
                new VolunteerDailyTaskByVolunteerAndTaskSpecification(volunteer.Id, id));

        if (volunteerTask == null || !volunteerTask.IsCompleted)
            return Result.Failure(DailyTaskErrors.NotCompleted);

        volunteerTask.IsCompleted = false;
        volunteerTask.CompletedAt = null;
        unitOfWork.Repository<VolunteerDailyTask>().Update(volunteerTask);

        volunteer.RevokeDailyTaskHours(task.Hours);

        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteDailyTaskAsync(int id)
    {
        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(id);
        if (task == null)
            return Result.Failure(DailyTaskErrors.NotFound);

        await imageService.DeleteAsync(task.PictureUrl);

        var volunteerTaskSpec = new VolunteerDailyTaskWithTaskIdSpecification(id);
        var volunteerTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(volunteerTaskSpec);

        foreach (var vdt in volunteerTasks)
        {
            unitOfWork.Repository<VolunteerDailyTask>().Delete(vdt);
        }

        unitOfWork.Repository<DailyTask>().Delete(task);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    private async Task<Result<IEnumerable<DailyTaskResponse>>> GetVolunteerCompletedTasksAsync(string? volunteerEmail)
    {
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure<IEnumerable<DailyTaskResponse>>(AuthErrors.Unauthorized);

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure<IEnumerable<DailyTaskResponse>>(VolunteerErrors.NotFound);

        var specification = new VolunteerDailyTaskWithDailyTaskSpecification(volunteer.Id, true);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(specification);

        var tasks = completedTasks.Select(vdt => vdt.DailyTask).ToList();
        var taskDtos = mapper.Map<IEnumerable<DailyTaskResponse>>(tasks).ToList();

        foreach (var task in taskDtos)
        {
            task.IsCompletedByCurrentUser = true;
        }

        return Result.Success<IEnumerable<DailyTaskResponse>>(taskDtos);
    }

    private async Task<Volunteer?> FindVolunteerAsync(string? volunteerEmail)
    {
        if (string.IsNullOrEmpty(volunteerEmail))
            return null;

        var user = await userManager.FindByEmailAsync(volunteerEmail);
        if (user == null)
            return null;

        return await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(user.Id));
    }

    private async Task<HashSet<int>> GetCompletedTaskIdsForVolunteer(string volunteerId)
    {
        var specification = new VolunteerCompletedTasksSpecification(volunteerId);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>().GetAllWithSpecAsync(specification);
        return completedTasks.Select(vdt => vdt.DailyTaskId).ToHashSet();
    }

    private async Task<Result<VolunteerTask>> GetVolunteerAndTaskAsync(
        int taskId, string? volunteerEmail)
    {
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure<VolunteerTask>(AuthErrors.Unauthorized);

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure<VolunteerTask>(VolunteerErrors.NotFound);

        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(taskId);
        if (task == null)
            return Result.Failure<VolunteerTask>(DailyTaskErrors.NotFound);

        return Result.Success(new VolunteerTask(volunteer, task));
    }

    private sealed record VolunteerTask(Volunteer Volunteer, DailyTask Task);
}
