using Core.Contracts.Requests.Auth;

using Core.Contracts.Requests.Auth;
namespace Core.Interfaces;

public interface IAuthService
{
    
    Task<Result<AuthResponse>> RegisterVolunteerAsync(RegisterVolunteerRequest model);
    Task<Result<AuthResponse>> RegisterCharityAsync(RegisterCharityRequest model);

    
    Task<Result<AuthResponse>> LoginAsync(LoginRequest model);
    Task<Result<AuthResponse>> LoginWithGoogleAsync(string IdToken);
    Task<Result<AuthResponse>> LoginWithFacebookAsync(string AccessToken);
    Task<Result<AuthResponse>> LoginWithTwitterAsync(string AccessToken, string AccessTokenSecret);

    
    Task<Result<AuthResponse>> RefreshTokenAsync(string? token);
    Task<Result> RevokeTokenAsync(string? token);

    
    Task<Result<AuthResponse>> GetCurrentUserAsync(string? email);
    Task<List<VolunteerResponse>> GetAllVolunteersAsync();
    Task<Result> ChangePasswordAsync(string? email, ChangePasswordRequest request);
    Task<bool> DeleteAccountAsync(string email);

    
    Task<Result> RequestPasswordResetAsync(string email);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest model);
    Task<Result> VerifyOtpAsync(string email, string otp);

    Task<Result> VerifyEmailAsync(string email, string otp);

    Task<Result> ResendVerificationCodeAsync(string email);
}
