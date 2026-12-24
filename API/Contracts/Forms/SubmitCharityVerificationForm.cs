namespace API.Contracts.Forms;

public class SubmitCharityVerificationForm
{
    public IFormFile Document { get; set; } = null!;

    public SubmitCharityVerificationRequest ToRequest() => new()
    {
        Document = Document.ToImageUpload(),
    };
}
