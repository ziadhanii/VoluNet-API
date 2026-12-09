namespace Core.Entities;

public class VolunteerDailyTask : BaseEntity
{
    public required string VolunteerId { get; set; }
    public required Volunteer Volunteer { get; set; }
    
    public int DailyTaskId { get; set; }
    public required DailyTask DailyTask { get; set; }
    
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedAt { get; set; }
}