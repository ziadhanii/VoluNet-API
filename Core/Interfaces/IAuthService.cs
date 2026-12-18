using Core.Common;
using Core.DTOs.Auth;

namespace Core.Interfaces;

public interface IAuthService
{
    // Registration
    Task<Result<AuthResponse>> RegisterVolunteerAsync(RegisterVolunteerRequest model);
    Task<Result<AuthResponse>> RegisterCharityAsync(RegisterCharityRequest model);

    // Login
    Task<Result<AuthResponse>> LoginAsync(LoginRequest model);
    Task<Result<AuthResponse>> LoginWithGoogleAsync(string IdToken);
    Task<Result<AuthResponse>> LoginWithFacebookAsync(string AccessToken);
    Task<Result<AuthResponse>> LoginWithTwitterAsync(string AccessToken, string AccessTokenSecret);

    // Token Management
    Task<Result<AuthResponse>> RefreshTokenAsync(string token);
    Task<bool> RevokeTokenAsync(string token);

    // Account Management
    Task<Result<AuthResponse>> GetCurrentUserAsync(string? email);
    Task<List<Volunteer>> GetAllVolunteersAsync();
    Task<Result> ChangePasswordAsync(string? email, ChangePasswordRequest request);
    Task<bool> DeleteAccount(string email);

    // Password Reset
    Task<Result> RequestPasswordResetAsync(string email);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest model);
    Task<Result> VerifyOtpAsync(string email, string otp);
}
