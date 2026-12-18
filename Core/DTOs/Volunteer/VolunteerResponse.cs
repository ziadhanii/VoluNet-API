namespace Core.DTOs.Volunteer;

public class VolunteerResponse
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int VolunteerHours { get; set; }
    public int? TotalVolunteerHours { get; set; }
    public int? HoursForOpportunities { get; set; }
    public int? HoursForDailyTasks { get; set; }
    public int? TotalYearsOfExperienceInVolunteering { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int Age { get; set; }
    public GenderType? Gender { get; set; }
    public Governorate Governorate { get; set; }
    public string? City { get; set; }
    public string? Bio { get; set; }
    public string? FacebookProfile { get; set; }
    public string? WhatsAppNumber { get; set; }
    public EducationType? Education { get; set; }
    public int? AvailableVolunteeringHours { get; set; }
    public List<InterestType>? Interests { get; set; }
    public List<SkillType>? Skills { get; set; }
}
