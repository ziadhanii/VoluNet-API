namespace API.Controllers;

public class AuthController(IAuthService authService, ITokenService tokenService) : BaseApiController
{
    [HttpPost("register-volunteer")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> RegisterVolunteer([FromBody] RegisterVolunteerRequest model)
        => this.WithRefreshTokenCookie(await authService.RegisterVolunteerAsync(model));

    [HttpPost("register-charity")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RegisterCharity([FromBody] RegisterCharityRequest model)
        => this.WithRefreshTokenCookie(await authService.RegisterCharityAsync(model));

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
        => this.WithRefreshTokenCookie(await authService.LoginAsync(model));

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest password)
        => (await authService.ChangePasswordAsync(User.GetEmail(), password)).ToNoContentOrProblem();

    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] ForgotPasswordRequest request)
        => (await authService.RequestPasswordResetAsync(request.Email)).ToNoContentOrProblem();

    [HttpPost("confirm-reset-password")]
    public async Task<IActionResult> ConfirmResetPassword([FromBody] ResetPasswordRequest model)
        => (await authService.ResetPasswordAsync(model)).ToNoContentOrProblem();

    [HttpPost("verify-email")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyOtpRequest model)
        => (await authService.VerifyEmailAsync(model.Email, model.Otp)).ToNoContentOrProblem();

    [HttpPost("resend-verification-code")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendVerificationCode([FromBody] ForgotPasswordRequest request)
        => (await authService.ResendVerificationCodeAsync(request.Email)).ToNoContentOrProblem();

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest model)
        => (await authService.VerifyOtpAsync(model.Email, model.Otp)).ToNoContentOrProblem();

    [Authorize]
    [HttpGet("current-user")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var result = await authService.GetCurrentUserAsync(User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [Authorize]
    [HttpGet("secret")]
    public IActionResult GetAuthorizedSecret()
        => Ok(new { message = User.ToAuthorizedSecretMessage() });

    [HttpGet("refresh-token")]
    public async Task<IActionResult> RefreshToken()
        => this.WithRefreshTokenCookie(await tokenService.RefreshAsync(Request.Cookies["refreshToken"]));

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        => this.WithRefreshTokenCookie(await tokenService.RefreshAsync(model.RefreshToken));

    [HttpPost("revoke-token")]
    public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenRequest model)
        => (await tokenService.RevokeAsync(model.Token ?? Request.Cookies["refreshToken"]))
            .ToNoContentOrProblem();
}
