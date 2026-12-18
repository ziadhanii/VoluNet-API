
namespace API.Controllers;

public class AuthController(IAuthService authService) : BaseApiController
{
    
    
    
    
    
    [HttpPost("register-volunteer")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> RegisterVolunteer([FromBody] RegisterVolunteerRequest model)
        => WithRefreshTokenCookie(await authService.RegisterVolunteerAsync(model));

    
    
    
    
    
    [HttpPost("register-charity")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RegisterCharity([FromBody] RegisterCharityRequest model)
        => WithRefreshTokenCookie(await authService.RegisterCharityAsync(model));

    
    
    
    
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
        => WithRefreshTokenCookie(await authService.LoginAsync(model));

    
    
    
    
    
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest password)
        => AsResultEnvelope(await authService.ChangePasswordAsync(User.GetEmail(), password));

    
    
    
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] ForgotPasswordRequest request)
        => AsResultEnvelope(await authService.RequestPasswordResetAsync(request.Email));

    
    
    
    
    
    [HttpPost("confirm-reset-password")]
    public async Task<IActionResult> ConfirmResetPassword([FromBody] ResetPasswordRequest model)
        => AsResultEnvelope(await authService.ResetPasswordAsync(model));

    
    
    
    
    
    [HttpPost("verify-email")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyOtpRequest model)
    {
        var result = await authService.VerifyEmailAsync(model.Email, model.Otp);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("resend-verification-code")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendVerificationCode([FromBody] ForgotPasswordRequest request)
    {
        var result = await authService.ResendVerificationCodeAsync(request.Email);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest model)
        => AsResultEnvelope(await authService.VerifyOtpAsync(model.Email, model.Otp));

    
    
    
    
    [Authorize]
    [HttpGet("current-user")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var result = await authService.GetCurrentUserAsync(User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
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

    
    
    
    
    [HttpGet("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        return string.IsNullOrEmpty(refreshToken)
            ? Result.Failure(AuthErrors.InvalidToken).ToProblem()
            : WithRefreshTokenCookie(await authService.RefreshTokenAsync(refreshToken));
    }

    
    
    
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        => WithRefreshTokenCookie(await authService.RefreshTokenAsync(model.RefreshToken));

    
    
    
    
    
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
