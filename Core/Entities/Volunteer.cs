
namespace Core.Entities;

public class Volunteer : ISoftDeletable, IAuditable, IHasDomainEvents
{
    public DomainEventCollection DomainEvents { get; } = new();

    
    
    
    
    
    public string Id { get; set; } = string.Empty;

    public AppUser User { get; set; } = null!;

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public int TotalVolunteerHours { get; set; }
    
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

    public int Age => DateOfBirth == null
        ? 0
        : (DateTime.Today.Year - DateOfBirth.Value.Year) -
          (DateOfBirth.Value.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - DateOfBirth.Value.Year)) ? 1 : 0);

    public int TotalPoints { get; set; }

    public DateTime? IdentityVerifiedAt { get; set; }
    public string? IdentityVerifiedByCharityId { get; set; }

    
    public ICollection<VolunteerReward> VolunteerRewards { get; set; } = new List<VolunteerReward>();

    public void CreditConfirmedHours(decimal hours)
    {
        var wholeHours = (int)hours;

        TotalVolunteerHours += wholeHours;
        HoursForOpportunities = (HoursForOpportunities ?? 0) + wholeHours;
    }

    public void CreditDailyTaskHours(int hours)
    {
        TotalVolunteerHours += hours;
        TotalPoints += hours;
        HoursForDailyTasks = (HoursForDailyTasks ?? 0) + hours;
    }

    public void RevokeDailyTaskHours(int hours)
    {
        TotalVolunteerHours = Math.Max(0, TotalVolunteerHours - hours);

        if (HoursForDailyTasks.HasValue)
            HoursForDailyTasks = Math.Max(0, HoursForDailyTasks.Value - hours);
    }

    public void RedeemPoints(int points) => TotalPoints -= points;

    public void ReviseRatedContribution(int previousHours, int newHours)
    {
        TotalVolunteerHours += newHours - previousHours;
        TotalPoints += newHours - previousHours;
    }

    public void VerifyIdentity(EgyptianNationalIdData identity, string charityId, DateTime now)
    {
        DateOfBirth = identity.BirthDate.ToDateTime(TimeOnly.MinValue);
        Gender = identity.Gender;

        if (identity.Governorate is not null)
            Governorate = identity.Governorate.Value;

        IdentityVerifiedAt = now;
        IdentityVerifiedByCharityId = charityId;
    }
    
}
