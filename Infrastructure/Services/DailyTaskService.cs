using Core.Notifications;
using System.Linq.Expressions;
using Core.Common;
using Core.DTOs.DailyTask;
using Core.Errors;
using Core.Interfaces;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class DailyTaskService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    UserManager<AppUser> userManager,
    Taw3nyContext dbContext,
    IImageService imageService,
    INotificationDispatcher notificationDispatcher)
    : IDailyTaskService
{
    public async Task<IEnumerable<DailyTaskResponse>> GetDailyTasksAsync(string? volunteerEmail)
    {
        const int tasksCount = 10;

        var tasks = await unitOfWork.Repository<DailyTask>().GetAllAsync();
        if (tasks.Count == 0)
            return Enumerable.Empty<DailyTaskResponse>();

        var random = new Random(DateTime.UtcNow.Date.GetHashCode());
        var randomTasks = tasks.OrderBy(_ => random.Next()).Take(tasksCount).ToList();

        var taskDtos = mapper.Map<IEnumerable<DailyTaskResponse>>(randomTasks).ToList();

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer == null)
            return taskDtos;

        var completedTaskIds = await GetCompletedTaskIdsForVolunteer(volunteer.Id);
        foreach (var taskDto in taskDtos)
        {
            taskDto.IsCompletedByCurrentUser = completedTaskIds.Contains(taskDto.Id);
        }

        return taskDtos;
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
        var task = mapper.Map<DailyTask>(request);

        if (request.TaskPicture != null)
        {
            var saved = await imageService.SaveAsync(request.TaskPicture.ToImageUpload());
            if (saved.IsFailure)
                return Result.Failure<DailyTaskResponse>(saved.Error);

            task.PictureUrl = saved.Value;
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

        mapper.Map(request, task);

        if (request.TaskPicture != null)
        {
            var replaced = await imageService.ReplaceAsync(request.TaskPicture.ToImageUpload(), task.PictureUrl);
            if (replaced.IsFailure)
                return Result.Failure<DailyTaskResponse>(replaced.Error);

            task.PictureUrl = replaced.Value;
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

        Expression<Func<VolunteerDailyTask, bool>> predicate =
            vdt => vdt.VolunteerId == volunteer.Id && vdt.DailyTaskId == id;

        var existingRecord = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetFirstOrDefaultAsync(predicate);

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

        volunteer.TotalVolunteerHours += task.Hours;
        volunteer.TotalPoints += task.Hours;
        volunteer.HoursForDailyTasks = (volunteer.HoursForDailyTasks ?? 0) + task.Hours;

        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            volunteer.Id,
            "إتمام مهمة",
            $"تم تسجيل إتمام المهمة: {task.Title}. أضيفت {task.Hours} ساعة إلى رصيدك.",
            ReceiverName: volunteer.User.FullName));

        return Result.Success();
    }

    public async Task<Result> UncompleteDailyTaskAsync(int id, string? volunteerEmail)
    {
        var lookupResult = await GetVolunteerAndTaskAsync(id, volunteerEmail);
        if (lookupResult.IsFailure)
            return Result.Failure(lookupResult.Error);

        var (volunteer, task) = lookupResult.Value;

        Expression<Func<VolunteerDailyTask, bool>> predicate =
            vdt => vdt.VolunteerId == volunteer.Id && vdt.DailyTaskId == id;

        var volunteerTask = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetFirstOrDefaultAsync(predicate);

        if (volunteerTask == null || !volunteerTask.IsCompleted)
            return Result.Failure(DailyTaskErrors.NotCompleted);

        volunteerTask.IsCompleted = false;
        volunteerTask.CompletedAt = null;
        unitOfWork.Repository<VolunteerDailyTask>().Update(volunteerTask);

        volunteer.TotalVolunteerHours = Math.Max(0, volunteer.TotalVolunteerHours - task.Hours);
        if (volunteer.HoursForDailyTasks.HasValue)
            volunteer.HoursForDailyTasks = Math.Max(0, volunteer.HoursForDailyTasks.Value - task.Hours);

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

    public async Task<Result<IEnumerable<DailyTaskResponse>>> GetVolunteerCompletedTasksAsync(string? volunteerEmail)
    {
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure<IEnumerable<DailyTaskResponse>>(AuthErrors.Unauthorized);

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure<IEnumerable<DailyTaskResponse>>(VolunteerErrors.NotFound);

        var spec = new VolunteerDailyTaskWithDailyTaskSpecification(volunteer.Id, true);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>()
            .GetAllWithSpecAsync(spec);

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

        return await dbContext.Volunteers.FirstOrDefaultAsync(v => v.Id == user.Id);
    }

    private async Task<HashSet<int>> GetCompletedTaskIdsForVolunteer(string volunteerId)
    {
        var spec = new VolunteerCompletedTasksSpecification(volunteerId);
        var completedTasks = await unitOfWork.Repository<VolunteerDailyTask>().GetAllWithSpecAsync(spec);
        return completedTasks.Select(vdt => vdt.DailyTaskId).ToHashSet();
    }

    private async Task<Result<(Volunteer Volunteer, DailyTask Task)>> GetVolunteerAndTaskAsync(
        int taskId, string? volunteerEmail)
    {
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure<(Volunteer, DailyTask)>(AuthErrors.Unauthorized);

        var volunteer = await FindVolunteerAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure<(Volunteer, DailyTask)>(VolunteerErrors.NotFound);

        var task = await unitOfWork.Repository<DailyTask>().GetByIdAsync(taskId);
        if (task == null)
            return Result.Failure<(Volunteer, DailyTask)>(DailyTaskErrors.NotFound);

        return Result.Success((volunteer, task));
    }
}
