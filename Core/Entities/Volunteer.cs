namespace Core.Entities;

public class Volunteer : Account
{
    public int VolunteerHours { get; set; }

    public ICollection<VolunteerInCharity> volunteerInCharity { get; set; } = new List<VolunteerInCharity>();
    public ICollection<VolunteerInOpportunity> volunteerInOpportunity { get; set; } = new List<VolunteerInOpportunity>();

    public ICollection<DailyTask> DailyTasks { get; set; } = new List<DailyTask>();
}