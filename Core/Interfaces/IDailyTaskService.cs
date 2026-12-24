using Core.Contracts.Requests.DailyTask;

using Core.Contracts.Requests.DailyTask;
namespace Core.Interfaces;

public interface IDailyTaskService
{
    Task<IEnumerable<DailyTaskResponse>> GetDailyTasksAsync(string? volunteerEmail);
    Task<Result<DailyTaskResponse>> GetDailyTaskAsync(int id, string? volunteerEmail);
    Task<Result<DailyTaskResponse>> CreateDailyTaskAsync(CreateDailyTaskRequest request);
    Task<Result<DailyTaskResponse>> UpdateDailyTaskAsync(int id, UpdateDailyTaskRequest request);
    Task<Result> CompleteDailyTaskAsync(int id, string? volunteerEmail);
    Task<Result> UncompleteDailyTaskAsync(int id, string? volunteerEmail);
    Task<Result> DeleteDailyTaskAsync(int id);
    Task<Result<IEnumerable<DailyTaskResponse>>> GetVolunteerCompletedTasksAsync(string? volunteerEmail);
}
