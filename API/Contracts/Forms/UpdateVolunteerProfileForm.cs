namespace API.Contracts.Forms;

public class UpdateVolunteerProfileForm
{
    public string? FullName { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }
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

    public UpdateVolunteerProfileRequest ToRequest() => new()
    {
        FullName = FullName,
        UserName = UserName,
        Email = Email,
        PhoneNumber = PhoneNumber,
        Address = Address,
        Description = Description,
        PictureImage = PictureImage.ToImageUpload(),
        DateOfBirth = DateOfBirth,
        Gender = Gender,
        Governorate = Governorate,
        City = City,
        Bio = Bio,
        FacebookProfile = FacebookProfile,
        WhatsAppNumber = WhatsAppNumber,
        Education = Education,
        AvailableVolunteeringHours = AvailableVolunteeringHours,
        Interests = Interests,
    };
}
