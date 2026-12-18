namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly OtpSettings _otpSettings;
    private readonly EmailSettings _mailSettings;

    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> mailSettings, IOptions<OtpSettings> otpSettings,
        ILogger<EmailService> logger)
    {
        _otpSettings = otpSettings.Value;
        _mailSettings = mailSettings.Value;
        _logger = logger;
    }

    public async Task<Result> SendEmailAsync(string recipientEmail, string subject, string bodyContent,
        IList<ImageUpload>? attachments = null)
    {
        var emailMessage = CreateEmailMessage(recipientEmail, subject, bodyContent, attachments);

        using var smtpClient = new SmtpClient();
        try
        {
            await smtpClient.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtpClient.SendAsync(new MessageSendRequest(emailMessage));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send an email to the mail server.");
            return Result.Failure(EmailErrors.SendFailed);
        }
        finally
        {
            await smtpClient.DisconnectAsync(true);
        }

        return Result.Success();
    }

    public async Task<Result> SendOtpEmailAsync(string email, string otp)
    {
        const string subject = "Password Reset";
        var body = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>One-Time Password (OTP) Confirmation</title>
</head>
<body style='font-family: Arial, sans-serif; color: #333;'>
    <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
        <h2 style='color: #4CAF50;'>One-Time Password (OTP) Confirmation</h2>
        <p>Dear User,</p>
        <p>Your one-time password (OTP) is:</p>
        <h3 style='background-color: #f4f4f4; padding: 10px; border-radius: 5px; text-align: center;'>
            <b>{otp}</b>
        </h3>
        <p>This OTP is valid for the next <b>{_otpSettings.OtpValidityDurationMinutes}</b> minutes. Please use it to complete your authentication process.</p>
        <p>If you did not request this OTP, please ignore this email or contact our support team.</p>
        <p>Best regards,<br>Taw3ny</p>
        <hr style='border: none; border-top: 1px solid #e0e0e0;' />
        <p style='font-size: 0.9em; color: #999;'>This is an automated message. Please do not reply.</p>
    </div>
</body>
</html>
";
        return await SendEmailAsync(email, subject, body);
    }

    private MimeMessage CreateEmailMessage(string recipientEmail, string subject, string bodyContent,
        IList<ImageUpload>? attachments)
    {
        var emailMessage = new MimeMessage
        {
            Subject = subject,
            Body = new TextPart("html") { Text = bodyContent }
        };

        emailMessage.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
        emailMessage.To.Add(MailboxAddress.Parse(recipientEmail));

        var bodyBuilder = new BodyBuilder { HtmlBody = bodyContent };

        if (attachments != null && attachments.Count > 0)
        {
            AttachFiles(bodyBuilder, attachments);
        }

        emailMessage.Body = bodyBuilder.ToMessageBody();

        return emailMessage;
    }

    private void AttachFiles(BodyBuilder bodyBuilder, IList<ImageUpload> attachments)
    {
        foreach (var file in attachments)
        {
            if (file.Length <= 0)
                continue;

            using var memoryStream = new MemoryStream();
            file.Content.CopyTo(memoryStream);
            bodyBuilder.Attachments.Add(file.FileName, memoryStream.ToArray(), ContentType.Parse(file.ContentType));
        }
    }

    private sealed class MessageSendRequest(MimeMessage message) : MailKit.SendRequest(message);
}
