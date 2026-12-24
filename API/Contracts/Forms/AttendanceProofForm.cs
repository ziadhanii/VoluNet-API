namespace API.Contracts.Forms;

public class AttendanceProofForm
{
    public List<IFormFile> Images { get; set; } = new();

    public AttendanceProofRequest ToRequest() => new()
    {
        Images = Images.Select(file => file.ToImageUpload()).OfType<ImageUpload>().ToList(),
    };
}
