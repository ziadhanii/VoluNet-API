namespace Core.Entities;

public class DailyTask : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public int Hours { get; set; }
    public string? Instructions { get; set; } = string.Empty;
    public string? Benefits { get; set; } = string.Empty;
    public string? Location { get; set; } = string.Empty;
    public string? PictureUrl { get; set; } = string.Empty;

    public ICollection<VolunteerDailyTask> VolunteerDailyTasks { get; set; } = new List<VolunteerDailyTask>();
}