using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Volunteer : Account
{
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

public enum GenderType
{
    Male = 1,
    Female
}

public enum InterestType
{
    None,
    Education,
    Environment,
    Healthcare,
    SocialWork,
    AnimalWelfare,
    Technology,
    Arts,
    Sports,
    Other
}

public enum SkillType
{
    None,
    Communication,
    Leadership,
    ProblemSolving,
    Teamwork,
    Technical,
    Creativity,
    ProjectManagement,
    Teaching,
    EventPlanning,
    Fundraising,
    PublicSpeaking,
    TeamLeadership,
    CommunityEngagement,
    FirstAid,
    TeachingAndMentoring,
    SocialMediaManagement,
    CrisisManagement,
    ConflictResolution,
    VolunteerCoordination,
    Counseling,
    TechnicalSupport,
    EnvironmentalAwareness,
    Other
}

public enum EducationType
{
    None,
    Primary,
    Preparatory,
    Secondary,
    HigherEducation,
    University,
    Graduate,
    Postgraduate,
    Other
}

public enum Governorate
{
    None,
    Alexandria,
    Aswan,
    Assiut,
    Beheira,
    BeniSuef,
    Cairo,
    Dakahlia,
    Damietta,
    Fayoum,
    Gharbia,
    Giza,
    Ismailia,
    KafrElSheikh,
    Luxor,
    Matrouh,
    Minya,
    Menoufia,
    NewValley,
    NorthSinai,
    PortSaid,
    Qaliubiya,
    Qena,
    RedSea,
    Sharqia,
    Sohag,
    SouthSinai,
    Suez
}