namespace Infrastructure.Services;

public class EmailService(
    IEmailTransport emailTransport,
    IEmailTemplateRenderer templateRenderer,
    IOptions<OtpSettings> otpSettings) : IEmailService
{
    private const string OtpTemplate = "otp";
    private const string OtpSubject = "Password Reset";

    private readonly OtpSettings _otpSettings = otpSettings.Value;

    public Task<Result> SendEmailAsync(string recipientEmail, string subject, string bodyContent,
        IList<ImageUpload>? attachments = null)
        => emailTransport.SendAsync(recipientEmail, subject, bodyContent, attachments);

    public Task<Result> SendOtpEmailAsync(string email, string otp)
    {
        var body = templateRenderer.Render(OtpTemplate, new Dictionary<string, string>
        {
            ["Otp"] = otp,
            ["ValidityMinutes"] = _otpSettings.OtpValidityDurationMinutes.ToString()
        });

        return SendEmailAsync(email, OtpSubject, body);
    }
}
