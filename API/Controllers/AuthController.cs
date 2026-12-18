using API.Abstractions;
using Core.Common;
using Core.DTOs.Auth;
using Core.Errors;

namespace API.Controllers;

/// <summary>
/// Controller responsible for authentication-related actions.
/// </summary>
public class AuthController(IAuthService authService) : BaseApiController
{
    /// <summary>
    /// Registers a new volunteer.
    /// </summary>
    /// <param name="model">The registration model containing volunteer data.</param>
    /// <returns>An IActionResult indicating the result of the registration.</returns>
    [HttpPost("register-volunteer")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> RegisterVolunteer([FromBody] RegisterVolunteerRequest model)
        => WithRefreshTokenCookie(await authService.RegisterVolunteerAsync(model));

    /// <summary>
    /// Registers a new charity.
    /// </summary>
    /// <param name="model">The registration model containing charity data.</param>
    /// <returns>An IActionResult indicating the result of the registration.</returns>
    [HttpPost("register-charity")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RegisterCharity([FromBody] RegisterCharityRequest model)
        => WithRefreshTokenCookie(await authService.RegisterCharityAsync(model));

    /// <summary>
    /// Logs in a user and generates a token.
    /// </summary>
    /// <param name="model">The login model containing user credentials.</param>
    /// <returns>An IActionResult indicating the result of the login.</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
        => WithRefreshTokenCookie(await authService.LoginAsync(model));

    /// <summary>
    /// Changes the user's password.
    /// </summary>
    /// <param name="password">The password change data.</param>
    /// <returns>An ActionResult indicating the result of the password change.</returns>
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest password)
        => AsResultEnvelope(await authService.ChangePasswordAsync(User.GetEmail(), password));

    /// <summary>
    /// Requests a password reset by sending an OTP to the specified email.
    /// </summary>
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] ForgotPasswordRequest request)
        => AsResultEnvelope(await authService.RequestPasswordResetAsync(request.Email));

    /// <summary>
    /// Confirms the OTP and resets the user's password.
    /// </summary>
    /// <param name="model">The ResetPasswordRequest containing email, OTP, and new password information.</param>
    /// <returns>An IActionResult indicating the result of the operation.</returns>
    [HttpPost("confirm-reset-password")]
    public async Task<IActionResult> ConfirmResetPassword([FromBody] ResetPasswordRequest model)
        => AsResultEnvelope(await authService.ResetPasswordAsync(model));

    /// <summary>
    /// Verifies an OTP code sent to the user's email.
    /// </summary>
    /// <param name="model">The VerifyOtpRequest containing email and OTP information.</param>
    /// <returns>An IActionResult indicating whether the OTP is valid.</returns>
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest model)
        => AsResultEnvelope(await authService.VerifyOtpAsync(model.Email, model.Otp));

    /// <summary>
    /// Gets the current authenticated user.
    /// </summary>
    /// <returns>An ActionResult containing the current user data.</returns>
    [Authorize]
    [HttpGet("current-user")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var result = await authService.GetCurrentUserAsync(User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a secret message for the authenticated user.
    /// </summary>
    [Authorize]
    [HttpGet("secret")]
    public IActionResult GetSecret()
    {
        return Ok(new
        {
            message =
                $"Hello, {User.FindFirstValue("FullName")} with u-id {User.FindFirstValue("uid")} . You are authorized to view this secret!"
        });
    }

    /// <summary>
    /// Refreshes the user's token using the refresh token from cookies.
    /// </summary>
    /// <returns>An IActionResult indicating the result of the token refresh.</returns>
    [HttpGet("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        return string.IsNullOrEmpty(refreshToken)
            ? Result.Failure(AuthErrors.InvalidToken).ToProblem()
            : WithRefreshTokenCookie(await authService.RefreshTokenAsync(refreshToken));
    }

    /// <summary>
    /// Refreshes the user's token using a provided refresh token.
    /// </summary>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        => WithRefreshTokenCookie(await authService.RefreshTokenAsync(model.RefreshToken));

    /// <summary>
    /// Revokes a user's refresh token.
    /// </summary>
    /// <param name="model">The model containing the token to revoke.</param>
    /// <returns>An IActionResult indicating the result of the revocation.</returns>
    [HttpPost("revoke-token")]
    public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenRequest model)
    {
        var token = model.Token ?? Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(token))
            return Result.Failure(AuthErrors.InvalidToken).ToProblem();

        return await authService.RevokeTokenAsync(token)
            ? AsResultEnvelope(Result.Success())
            : AsResultEnvelope(Result.Failure(AuthErrors.InvalidToken));
    }

    private IActionResult AsResultEnvelope(Result result)
        => result.IsSuccess ? NoContent() : result.ToProblem();

    private IActionResult WithRefreshTokenCookie(Result<AuthResponse> result)
    {
        if (result.IsFailure)
            return result.ToProblem();

        if (result.Value!.RefreshToken != null)
            SetRefreshTokenInCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);

        return Ok(result.Value);
    }

    private void SetRefreshTokenInCookie(string refreshToken, DateTime expiration)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Expires = expiration
        };
        Response.Cookies.Append("refreshToken", refreshToken, options);
    }
}
