namespace Core.Entities;

public class Charity : Account
{
    public string? WebsiteUrl { get; set; }
    public string? FacebookLink { get; set; }
    public string? InstagramLink { get; set; }
    public string? RegistrationNumber { get; set; }
    public ICollection<VolunteerInCharity> VolunteerCharities { get; set; } = new List<VolunteerInCharity>();
    public ICollection<VolunteerOpportunity> VolunteerOpportunities { get; set; } = new List<VolunteerOpportunity>();

}