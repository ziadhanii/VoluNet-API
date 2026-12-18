
namespace Core.Interfaces;

public interface  IEmailService
{
    Task<Result> SendEmailAsync(string mailto, string subject, string body, IList<IFormFile>? attachment = null);
    
    Task<Result> SendOtpEmailAsync(string email, string otp);

}