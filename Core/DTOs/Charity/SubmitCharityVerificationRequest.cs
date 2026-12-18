namespace Core.DTOs.Charity;

/// <summary>
/// The proof a charity uploads: its registration paper, a scan or a photo of it.
/// </summary>
public class SubmitCharityVerificationRequest
{
    public IFormFile Document { get; set; } = null!;
}
