using System.ComponentModel.DataAnnotations.Schema;
using Core.Enums;

namespace Core.Entities;

public class Volunteer : Account
{
    public int VolunteerHours { get; set; }
    public int? TotalVolunteerHours => (HoursForOpportunities ?? 0) + (HoursForDailyTasks ?? 0);
    public int? HoursForOpportunities { get; set; }
    public int? TotalYearsOfExperienceInVolunteering { get; set; }
    public int? HoursForDailyTasks { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public GenderType? Gender { get; set; } = GenderType.Male;
    public Governorate Governorate { get; set; } = Governorate.None;
    public string? City { get; set; } = string.Empty;
    public string? Bio { get; set; } = string.Empty;
    public string? FacebookProfile { get; set; }
    public string? WhatsAppNumber { get; set; }

    public EducationType? Education { get; set; } = EducationType.None;

    public int? AvailableVolunteeringHours { get; set; }
    [NotMapped] public double TrustScore => CalculateTrustScore();
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
    public IdentityVerification? IdentityVerification { get; set; }

    public List<VolunteerInCharity> volunteerInCharity { get; set; } = new();
    public List<VolunteerInOpportunity> volunteerInOpportunity { get; set; } = new();
    public List<DailyTask> DailyTasks { get; set; } = new();

    public List<InterestType>? Interests { get; set; } = new();
    public List<SkillType>? Skills { get; set; } = new();

    public int Age => DateOfBirth == null
        ? 0
        : (DateTime.Today.Year - DateOfBirth.Value.Year) -
          (DateOfBirth.Value.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - DateOfBirth.Value.Year)) ? 1 : 0);

    private double CalculateTrustScore()
    {
        double score = 0;

        if (!string.IsNullOrEmpty(Bio) && !string.IsNullOrEmpty(City) && DateOfBirth.HasValue)
            score += 20;

        if (VerificationStatus == VerificationStatus.Verified)
            score += 30;

        if (TotalVolunteerHours.HasValue)
        {
            score += Math.Min(TotalVolunteerHours.Value / 100, 20);
        }

        if (Education.HasValue && Education.Value != EducationType.None)
            score += 10;

        if (Skills?.Any() == true)
            score += Math.Min(Skills.Count * 2, 20);

        return Math.Min(score, 100);
    }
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