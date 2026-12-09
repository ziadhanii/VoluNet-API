using Core.Entities;

namespace Core.Interfaces;

public interface IAuthService
{
    // Registration
    Task<AuthModelToReturn> RegisterVolunteerAsync(RegisterVolunteerModel model);
    Task<AuthModelToReturn> RegisterCharityAsync(RegisterCharityModel model);

    // Login
    Task<AuthModelToReturn> LoginAsync(LoginModel model);
    Task<AuthModelToReturn> LoginWithGoogleAsync(string IdToken);
    Task<AuthModelToReturn> LoginWithFacebookAsync(string AccessToken);
    Task<AuthModelToReturn> LoginWithTwitterAsync(string AccessToken, string AccessTokenSecret);
    

    // Token Management
    Task<AuthModelToReturn> RefreshTokenAsync(string token);
    Task<bool> RevokeTokenAsync(string token);

    // Account Management
    Task<AuthModelToReturn> GetCurrentUserAsync(string email);
    Task<List<Volunteer>> GetAllVolunteersAsync();
    Task<IdentityResult> ChangePasswordAsync(string email, string currentPassword, string newPassword);
    Task<bool> DeleteAccount(string email);

    // Password Reset
    Task<bool> RequestPasswordResetAsync(string email);
    Task<bool> VerifyOtpAndResetPasswordAsync(string email, string otp, string newPassword);
}