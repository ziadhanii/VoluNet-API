namespace Core.Contracts.Requests.Charity;

public class SubmitCharityVerificationRequest
{
    public ImageUpload Document { get; set; } = null!;
}
