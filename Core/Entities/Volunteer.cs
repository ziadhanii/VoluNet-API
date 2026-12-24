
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
    public DateTime? DateOfBirth { get; private set; }
    public GenderType? Gender { get; private set; } = GenderType.Male;
    public Governorate Governorate { get; private set; } = Governorate.None;
    public string? City { get; private set; } = string.Empty;
    public string? Bio { get; private set; } = string.Empty;
    public string? FacebookProfile { get; private set; }
    public string? WhatsAppNumber { get; private set; }

    public EducationType? Education { get; private set; } = EducationType.None;

    public int? AvailableVolunteeringHours { get; private set; }
    
    public List<VolunteerInCharity> VolunteerInCharities { get; set; } = new();
    public List<VolunteerInOpportunity> VolunteerInOpportunities { get; set; } = new();
    public List<VolunteerDailyTask> VolunteerDailyTasks { get; set; } = new();
    
    

    public List<InterestType>? Interests { get; private set; } = new();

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

    public static Volunteer Register(string id, Governorate governorate)
        => new() { Id = id, Governorate = governorate };

    public static Volunteer Seed(string id, VolunteerProfileDetails details, int totalHours,
        int hoursForOpportunities, int totalPoints, DateTime? identityVerifiedAt,
        string? identityVerifiedByCharityId, DateTime createdAt)
    {
        var volunteer = new Volunteer
        {
            Id = id,
            TotalVolunteerHours = totalHours,
            HoursForOpportunities = hoursForOpportunities,
            TotalPoints = totalPoints,
            IdentityVerifiedAt = identityVerifiedAt,
            IdentityVerifiedByCharityId = identityVerifiedByCharityId,
            CreatedAt = createdAt
        };

        volunteer.UpdateProfile(details);

        return volunteer;
    }

    public void UpdateProfile(VolunteerProfileDetails details)
    {
        DateOfBirth = details.DateOfBirth ?? DateOfBirth;
        Gender = details.Gender ?? Gender;

        if (details.Governorate is not null)
            Governorate = details.Governorate.Value;

        City = details.City ?? City;
        Bio = details.Bio ?? Bio;
        FacebookProfile = details.FacebookProfile ?? FacebookProfile;
        WhatsAppNumber = details.WhatsAppNumber ?? WhatsAppNumber;
        Education = details.Education ?? Education;
        AvailableVolunteeringHours = details.AvailableVolunteeringHours ?? AvailableVolunteeringHours;

        if (details.Interests is not null)
            Interests = details.Interests.ToList();
    }
}
