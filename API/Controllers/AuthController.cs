using API.Abstractions;
using API.DTOs.Auth;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

/// <summary>
/// Controller responsible for authentication-related actions.
/// </summary>
public class AuthController(
    IAuthService authService,
    UserManager<Volunteer> volunteerManager,
    UserManager<Charity> charityManager,
    IOTPService otpService)
    : BaseApiController
{
    /// <summary>
    /// Registers a new volunteer.
    /// </summary>
    /// <param name="model">The registration model containing volunteer data.</param>
    /// <returns>An IActionResult indicating the result of the registration.</returns>
    [HttpPost("register-volunteer")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> RegisterVolunteer([FromBody] RegisterVolunteerModel model)
    {
        if (await volunteerManager.FindByEmailAsync(model.Email) != null)
            return Result.Failure(AuthErrors.EmailAlreadyInUse).ToProblem();

        if (!model.HasAcceptedTerms)
            return Result.Failure(AuthErrors.TermsNotAccepted).ToProblem();

        var result = await authService.RegisterVolunteerAsync(model);

        if (!result.IsAuthenticated)
            return Result.Failure(new Error("Auth.RegistrationFailed", result.Message ?? "Registration failed.", 400)).ToProblem();

        if (result.RefreshToken != null)
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Registers a new charity.
    /// </summary>
    /// <param name="model">The registration model containing charity data.</param>
    /// <returns>An IActionResult indicating the result of the registration.</returns>
    [HttpPost("register-charity")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RegisterCharity([FromBody] RegisterCharityModel model)
    {
        if (await charityManager.FindByEmailAsync(model.Email) != null)
            return Result.Failure(AuthErrors.EmailAlreadyInUse).ToProblem();

        if (!model.HasAcceptedTerms)
            return Result.Failure(AuthErrors.TermsNotAccepted).ToProblem();

        var result = await authService.RegisterCharityAsync(model);

        if (!result.IsAuthenticated)
            return Result.Failure(new Error("Auth.RegistrationFailed", result.Message ?? "Registration failed.", 400)).ToProblem();

        if (result.RefreshToken != null)
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Logs in a user and generates a token.
    /// </summary>
    /// <param name="model">The login model containing user credentials.</param>
    /// <returns>An IActionResult indicating the result of the login.</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        var result = await authService.LoginAsync(model);

        if (!result.IsAuthenticated)
            return Result.Failure(AuthErrors.InvalidCredentials).ToProblem();

        if (!string.IsNullOrEmpty(result.RefreshToken))
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Changes the user's password.
    /// </summary>
    /// <param name="password">The password change data.</param>
    /// <returns>An ActionResult indicating the result of the password change.</returns>
    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordDto password)
    {
        var email = User.GetEmail() ?? User.FindFirstValue("Email");
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await authService.ChangePasswordAsync(email, password.CurrentPassword, password.NewPassword);

        return result.Succeeded
            ? Ok(Result.Success())
            : Result.Failure(AuthErrors.PasswordChangeFailed).ToProblem();
    }

    /// <summary>
    /// Requests a password reset by sending an OTP to the specified email.
    /// </summary>
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure(AuthErrors.InvalidEmail).ToProblem();

        var success = await authService.RequestPasswordResetAsync(email);

        return success
            ? Ok(Result.Success())
            : Result.Failure(AuthErrors.UserNotFound).ToProblem();
    }

    /// <summary>
    /// Confirms the OTP and resets the user's password.
    /// </summary>
    /// <param name="model">The ResetPasswordModel containing email, OTP, and new password information.</param>
    /// <returns>An IActionResult indicating the result of the operation.</returns>
    [HttpPost("confirm-reset-password")]
    public async Task<IActionResult> ConfirmResetPassword([FromBody] ResetPasswordModel model)
    {
        var success = await authService.VerifyOtpAndResetPasswordAsync(model.Email, model.Otp, model.NewPassword);

        return success
            ? Ok(Result.Success())
            : Result.Failure(AuthErrors.InvalidOtp).ToProblem();
    }

    /// <summary>
    /// Verifies an OTP code sent to the user's email.
    /// </summary>
    /// <param name="model">The VerifyOtpDto containing email and OTP information.</param>
    /// <returns>An IActionResult indicating whether the OTP is valid.</returns>
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto model)
    {
        return await otpService.VerifyOtpAsync(model.Email, model.Otp)
            ? Ok(Result.Success())
            : Result.Failure(AuthErrors.InvalidOtp).ToProblem();
    }

    /// <summary>
    /// Gets the current authenticated user.
    /// </summary>
    /// <returns>An ActionResult containing the current user data.</returns>
    [Authorize]
    [HttpGet("current-user")]
    public async Task<ActionResult> GetCurrentUser()
    {
        var email = User.GetEmail();
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var user = await authService.GetCurrentUserAsync(email);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound).ToProblem();

        return Ok(user);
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
        if (string.IsNullOrEmpty(refreshToken))
            return Result.Failure(AuthErrors.InvalidToken).ToProblem();

        var result = await authService.RefreshTokenAsync(refreshToken);

        if (!result.IsAuthenticated)
            return Result.Failure(new Error("Auth.RefreshFailed", result.Message ?? "Invalid token.", 400)).ToProblem();

        if (result.RefreshToken != null)
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Refreshes the user's token using a provided refresh token.
    /// </summary>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenModel model)
    {
        var result = await authService.RefreshTokenAsync(model.RefreshToken);

        if (!result.IsAuthenticated)
            return Result.Failure(new Error("Auth.RefreshFailed", result.Message ?? "Invalid token.", 400)).ToProblem();

        if (result.RefreshToken != null)
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Revokes a user's refresh token.
    /// </summary>
    /// <param name="model">The model containing the token to revoke.</param>
    /// <returns>An IActionResult indicating the result of the revocation.</returns>
    [HttpPost("revoke-token")]
    public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenModel model)
    {
        var token = model.Token ?? Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(token))
            return Result.Failure(AuthErrors.InvalidToken).ToProblem();

        var result = await authService.RevokeTokenAsync(token);

        return result
            ? Ok(Result.Success())
            : Result.Failure(AuthErrors.InvalidToken).ToProblem();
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
