namespace Core.Entities;

public class Volunteer : Account
{
    public ICollection<VolunteerInCharity> VolunteerCharities { get; set; } = new List<VolunteerInCharity>();
}