
namespace Core.Interfaces;

public interface  IEmailService
{
    Task<Result> SendEmailAsync(string mailto, string subject, string body, IList<ImageUpload>? attachment = null);
    
    Task<Result> SendOtpEmailAsync(string email, string otp);

}