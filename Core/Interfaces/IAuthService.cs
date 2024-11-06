using Core.Entities;
using Core.Models.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Core.Interfaces;

public interface IAuthService
{
    Task<AuthModelToReturn> RegisterVolunteerAsync(RegisterVolunteerModel model);
    Task<AuthModelToReturn> RegisterCharityAsync(RegisterCharityModel model);
    Task<AuthModelToReturn> LoginAsync(LoginModel model);
    Task<AuthModelToReturn> RefreshTokenAsync(string token);

    Task<bool> RevokeTokenAsync(string token);
    Task<IdentityResult> ChangePasswordAsync(string email, string currentPassword, string newPassword);
    Task<AuthModelToReturn> GetCurrentUserAsync(string email);

    Task<bool> RequestPasswordResetAsync(string email);
    Task<bool> VerifyOtpAndResetPasswordAsync(string email, string otp, string newPassword);

}