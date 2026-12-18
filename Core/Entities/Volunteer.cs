using Core.Entities.Auth;

namespace Core.Entities;

public class Volunteer : ISoftDeletable, IAuditable
{
    /// <summary>
    /// The volunteer's own key. It is the same value as the user's key and is
    /// also the foreign key to it, so every id the app and the client already
    /// hold keeps pointing at the same person.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    public AppUser User { get; set; } = null!;

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public int TotalVolunteerHours { get; set; }
    //public int? TotalVolunteerHours => (HoursForOpportunities ?? 0) + (HoursForDailyTasks ?? 0);
    public int? HoursForOpportunities { get; set; }
    public int? HoursForDailyTasks { get; set; }
    public int? TotalYearsOfExperienceInVolunteering { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public GenderType? Gender { get; set; } = GenderType.Male;
    public Governorate Governorate { get; set; } = Governorate.None;
    public string? City { get; set; } = string.Empty;
    public string? Bio { get; set; } = string.Empty;
    public string? FacebookProfile { get; set; }
    public string? WhatsAppNumber { get; set; }

    public EducationType? Education { get; set; } = EducationType.None;

    public int? AvailableVolunteeringHours { get; set; }
    
    public List<VolunteerInCharity> VolunteerInCharities { get; set; } = new();
    public List<VolunteerInOpportunity> VolunteerInOpportunities { get; set; } = new();
    public List<VolunteerDailyTask> VolunteerDailyTasks { get; set; } = new();
    
    

    public List<InterestType>? Interests { get; set; } = new();
    public List<SkillType>? Skills { get; set; } = new();

    public int Age => DateOfBirth == null
        ? 0
        : (DateTime.Today.Year - DateOfBirth.Value.Year) -
          (DateOfBirth.Value.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - DateOfBirth.Value.Year)) ? 1 : 0);

    public int TotalPoints { get; set; }

    // Navigation properties for rewards
    public ICollection<VolunteerReward> VolunteerRewards { get; set; } = new List<VolunteerReward>();
    
}
