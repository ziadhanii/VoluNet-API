namespace Core.Interfaces;

public interface IEmailTransport
{
    Task<Result> SendAsync(string recipientEmail, string subject, string htmlBody,
        IList<ImageUpload>? attachments = null);
}
