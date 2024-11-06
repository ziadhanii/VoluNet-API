using Microsoft.AspNetCore.Http;

namespace Core.Interfaces;

public interface  IEmailService
{
    Task SendEmailAsync(string mailto, string subject, string body, IList<IFormFile>? attachment = null );
    
    Task SendOtpEmailAsync(string email, string otp);

}