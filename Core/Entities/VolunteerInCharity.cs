namespace Core.Entities;

public class VolunteerInCharity
{
    public string VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; }

    public string CharityId { get; set; }
    public Charity Charity { get; set; }
    
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow; 

}