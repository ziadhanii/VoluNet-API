using Core.Errors;

namespace Core.Entities;

public class VolunteerDailyTask : BaseEntity
{
    private VolunteerDailyTask()
    {
    }

    public string VolunteerId { get; private set; } = string.Empty;

    public Volunteer Volunteer { get; private set; } = null!;

    public int DailyTaskId { get; private set; }

    public DailyTask DailyTask { get; private set; } = null!;

    public bool IsCompleted { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public static VolunteerDailyTask Complete(Volunteer volunteer, DailyTask task, DateTime now)
        => new()
        {
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            DailyTask = task,
            IsCompleted = true,
            CompletedAt = now
        };

    public Result MarkCompleted(DateTime now)
    {
        if (IsCompleted)
            return Result.Failure(DailyTaskErrors.AlreadyCompleted);

        IsCompleted = true;
        CompletedAt = now;

        return Result.Success();
    }

    public Result MarkIncomplete()
    {
        if (!IsCompleted)
            return Result.Failure(DailyTaskErrors.NotCompleted);

        IsCompleted = false;
        CompletedAt = null;

        return Result.Success();
    }
}
