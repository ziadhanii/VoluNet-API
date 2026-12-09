using API.DTOs.Auth;

namespace API.Controllers;

/// <summary>
/// Controller responsible for authentication-related actions.
/// </summary>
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
            return BadRequest(new ApiResponse(400, "It seems this email is already in use. Please try another one."));

        if (!model.HasAcceptedTerms)
            return BadRequest(new ApiResponse(400, "Please accept the terms and conditions to proceed."));

        var result = await authService.RegisterVolunteerAsync(model);

        if (result.RefreshToken != null) SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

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
            return BadRequest(new ApiResponse(400, "This email is already registered. Please choose a different one."));

        if (!model.HasAcceptedTerms)
            return BadRequest(new ApiResponse(400, "You need to accept the terms and conditions before registering."));

        var result = await authService.RegisterCharityAsync(model);

        if (!result.IsAuthenticated)
            return BadRequest(new ApiResponse(400, result.Message));

        if (result.RefreshToken != null) SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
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
            return BadRequest(new ApiResponse(400,
                "Invalid credentials. Please check your email and password and try again."));

        if (!string.IsNullOrEmpty(result.RefreshToken))
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Login a user using Google authentication.
    /// </summary>
    /// <param name="google">The Google login details containing the ID token.</param>
    /// <returns>Returns an authentication model if successful, or an error response if not.</returns>
    [HttpPost("login-google")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> LoginWithGoogle([FromBody] GoogleLoginDTO google)
    {
        if (google == null || string.IsNullOrEmpty(google.IdToken))
            return BadRequest(new ApiResponse(400, "Google ID Token is required"));

        var result = await authService.LoginWithGoogleAsync(google.IdToken);

        if (result is not { IsAuthenticated: true })
            return BadRequest(new ApiResponse(400,
                "Invalid credentials. Please check your email and password and try again."));

        if (!string.IsNullOrEmpty(result.RefreshToken))
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Login a user using Facebook authentication.
    /// </summary>
    /// <param name="facebook">The Facebook login details containing the access token.</param>
    /// <returns>Returns an authentication model if successful, or an error response if not.</returns>
    [HttpPost("login-facebook")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> LoginWithFacebook([FromBody] FacebookLoginDTO facebook)
    {
        if (facebook == null || string.IsNullOrEmpty(facebook.AccessToken))
            return BadRequest(new ApiResponse(400, "Facebook access token is required"));

        var result = await authService.LoginWithFacebookAsync(facebook.AccessToken);

        if (result is not { IsAuthenticated: true })
            return BadRequest(new ApiResponse(400, "Invalid Facebook login"));

        if (!string.IsNullOrEmpty(result.RefreshToken))
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Login a user using Twitter authentication.
    /// </summary>
    /// <param name="twitter">The Twitter login details containing the access token and secret.</param>
    /// <returns>Returns an authentication model if successful, or an error response if not.</returns>
    [HttpPost("login-twitter")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> LoginWithTwitter([FromBody] TwitterLoginDTO twitter)
    {
        if (twitter == null || string.IsNullOrEmpty(twitter.AccessToken) ||
            string.IsNullOrEmpty(twitter.AccessTokenSecret))
            return BadRequest(new ApiResponse(400, "Twitter access token and secret are required"));

        var result = await authService.LoginWithTwitterAsync(twitter.AccessToken, twitter.AccessTokenSecret);

        if (result is not { IsAuthenticated: true })
            return BadRequest(new ApiResponse(400, "Invalid Twitter login"));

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
        var email = User.FindFirstValue("Email");
        if (email == null) return Unauthorized(new ApiResponse(401, "You need to log in to change your password."));

        var result = await authService.ChangePasswordAsync(email, password.CurrentPassword, password.NewPassword);

        if (result.Succeeded)
            return Ok(new ApiResponse(200, "Your password has been successfully updated."));

        return BadRequest(new ApiResponse(400,
            "We couldn't change your password. Please check your current password and try again."));
    }

    /// <summary>
    /// Requests a password reset by sending an OTP to the specified email.
    /// </summary>
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new ApiResponse(400, "Please provide an email address."));
        }

        var success = await authService.RequestPasswordResetAsync(email);

        if (!success)
            return BadRequest(new ApiResponse(404,
                "We couldn't find a user with that email. Please check and try again."));

        return Ok(new ApiResponse(200, "An OTP has been sent to your email address. Please check your inbox."));
    }

    /// <summary>
    /// Confirms the OTP and resets the user's password.
    /// </summary>
    /// <param name="model">The ResetPasswordModel containing email, OTP, and new password information.</param>
    /// <returns>An IActionResult indicating the result of the operation.</returns>
    [HttpPost("confirm-reset-password")]
    public async Task<IActionResult> ConfirmResetPassword([FromBody] ResetPasswordModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse(400, "Please provide valid information to reset your password."));

        var success = await authService.VerifyOtpAndResetPasswordAsync(model.Email, model.Otp, model.NewPassword);
        if (!success)
            return BadRequest(new ApiResponse(400, "The OTP or email you provided is incorrect. Please try again."));

        return Ok(new ApiResponse(200,
            "Your password has been successfully reset. You can now log in with your new password."));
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
            ? Ok(new ApiResponse(200, "OTP verification successful"))
            : BadRequest(new ApiResponse(400, "The OTP is invalid or has expired"));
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
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var user = await authService.GetCurrentUserAsync(email);

        if (user == null)
            return NotFound(new ApiResponse(404, "We couldn't find your account. Please try logging in again."));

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

        var result = await authService.RefreshTokenAsync(refreshToken);

        if (!result.IsAuthenticated)
            return BadRequest(new ApiResponse(400, result.Message)); // Consider refining the message here too

        if (result.RefreshToken != null) SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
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
            return BadRequest(new ApiResponse(400, result.Message));

        if (result.RefreshToken != null) SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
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
            return BadRequest(new ApiResponse(400, "We need a token to proceed. Please provide one."));

        var result = await authService.RevokeTokenAsync(token);

        if (!result)
            return BadRequest(new ApiResponse(400, "The provided token is invalid. Please try again."));

        return Ok();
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