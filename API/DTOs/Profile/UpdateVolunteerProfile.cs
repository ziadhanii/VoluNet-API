namespace API.DTOs.Profile;

public class UpdateVolunteerProfile
{
    public string? FullName { get; set; }
    public string? UserName { get; set; } 
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }

    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile? PictureImage { get; set; }

    public DateTime? DateOfBirth { get; set; }
    public GenderType? Gender { get; set; }
    public Governorate? Governorate { get; set; }
    public string? City { get; set; }
    public string? Bio { get; set; }
    public string? FacebookProfile { get; set; }
    public string? WhatsAppNumber { get; set; }
    public EducationType? Education { get; set; }
    public int? AvailableVolunteeringHours { get; set; }
    public List<InterestType>? Interests { get; set; }
    public List<SkillType>? Skills { get; set; }
    public double TrustScore { get; set; }
}