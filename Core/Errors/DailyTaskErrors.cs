namespace Core.Errors;

public static class DailyTaskErrors
{
    public static readonly Error NotFound = new("DailyTask.NotFound", "Daily task not found.", 404);
    public static readonly Error AlreadyCompleted = new("DailyTask.AlreadyCompleted", "This task is already marked as completed.", 400);
    public static readonly Error NotCompleted = new("DailyTask.NotCompleted", "This task is not marked as completed by you.", 400);
    public static readonly Error TitleRequired = new("DailyTask.TitleRequired", "A title is required.", 400);
    public static readonly Error DescriptionRequired = new("DailyTask.DescriptionRequired", "A description is required.", 400);
    public static readonly Error InvalidHours = new("DailyTask.InvalidHours", "Hours must be greater than zero.", 400);
    public static readonly Error UpdateHoursFailed = new("DailyTask.UpdateHoursFailed", "Error updating volunteer hours.", 400);
}
