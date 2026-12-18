using Core.Entities;

namespace Core.Interfaces;

public interface IAuthService
{
    // Registration
    Task<AuthResponse> RegisterVolunteerAsync(RegisterVolunteerRequest model);
    Task<AuthResponse> RegisterCharityAsync(RegisterCharityRequest model);

    // Login
    Task<AuthResponse> LoginAsync(LoginRequest model);
    Task<AuthResponse> LoginWithGoogleAsync(string IdToken);
    Task<AuthResponse> LoginWithFacebookAsync(string AccessToken);
    Task<AuthResponse> LoginWithTwitterAsync(string AccessToken, string AccessTokenSecret);
    

    // Token Management
    Task<AuthResponse> RefreshTokenAsync(string token);
    Task<bool> RevokeTokenAsync(string token);

    // Account Management
    Task<AuthResponse> GetCurrentUserAsync(string email);
    Task<List<Volunteer>> GetAllVolunteersAsync();
    Task<IdentityResult> ChangePasswordAsync(string email, string currentPassword, string newPassword);
    Task<bool> DeleteAccount(string email);

    // Password Reset
    Task<bool> RequestPasswordResetAsync(string email);
    Task<bool> VerifyOtpAndResetPasswordAsync(string email, string otp, string newPassword);
}