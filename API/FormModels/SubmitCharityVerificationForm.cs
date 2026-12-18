namespace API.FormModels;

public class SubmitCharityVerificationForm
{
    public IFormFile Document { get; set; } = null!;

    public SubmitCharityVerificationRequest ToRequest() => new()
    {
        Document = Document.ToImageUpload(),
    };
}
