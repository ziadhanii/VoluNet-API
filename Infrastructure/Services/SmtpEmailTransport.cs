namespace Infrastructure.Services;

public class SmtpEmailTransport(
    IOptions<EmailSettings> mailSettings,
    ILogger<SmtpEmailTransport> logger) : IEmailTransport
{
    private readonly EmailSettings _mailSettings = mailSettings.Value;

    public async Task<Result> SendAsync(string recipientEmail, string subject, string htmlBody,
        IList<ImageUpload>? attachments = null)
    {
        var emailMessage = CreateEmailMessage(recipientEmail, subject, htmlBody, attachments);

        using var smtpClient = new SmtpClient();
        try
        {
            await smtpClient.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtpClient.SendAsync(new MessageSendRequest(emailMessage));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to send an email to the mail server.");
            return Result.Failure(EmailErrors.SendFailed);
        }
        finally
        {
            await smtpClient.DisconnectAsync(true);
        }

        return Result.Success();
    }

    private MimeMessage CreateEmailMessage(string recipientEmail, string subject, string htmlBody,
        IList<ImageUpload>? attachments)
    {
        var emailMessage = new MimeMessage
        {
            Subject = subject,
            Body = new TextPart("html") { Text = htmlBody }
        };

        emailMessage.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
        emailMessage.To.Add(MailboxAddress.Parse(recipientEmail));

        var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };

        if (attachments is { Count: > 0 })
            AttachFiles(bodyBuilder, attachments);

        emailMessage.Body = bodyBuilder.ToMessageBody();

        return emailMessage;
    }

    private static void AttachFiles(BodyBuilder bodyBuilder, IList<ImageUpload> attachments)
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
