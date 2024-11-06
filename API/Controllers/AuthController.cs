using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using API.DTOs;
using API.Errors;
using API.Settings;
using Core.Entities;
using Core.Interfaces;
using Core.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // For IFormFile
using System.IO; // For File and Path

namespace API.Controllers;

/// <summary>
/// Controller responsible for authentication-related actions.
/// </summary>
/// <summary>
/// Controller responsible for authentication-related actions.
/// </summary>
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;
    private readonly UserManager<Volunteer> _volunteerManager;
    private readonly UserManager<Charity> _charityManager;
    private readonly UserManager<Account> _accountManager;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly string _imagesPath;


    public AuthController(
        IAuthService authService,
        UserManager<Volunteer> volunteerManager,
        UserManager<Charity> charityManager,
        UserManager<Account> accountManager,
        IWebHostEnvironment webHostEnvironment)
    {
        _authService = authService;
        _volunteerManager = volunteerManager;
        _charityManager = charityManager;
        _accountManager = accountManager;
        _webHostEnvironment = webHostEnvironment;
        _imagesPath = $"{_webHostEnvironment.WebRootPath}{FileSettings.ImagesPath}";
    }

    /// <summary>
    /// Registers a new volunteer.
    /// </summary>
    /// <param name="model">The registration model containing volunteer data.</param>
    /// <returns>An IActionResult indicating the result of the registration.</returns>
    [HttpPost("register-volunteer")]
    public async Task<IActionResult> RegisterVolunteer([FromBody] RegisterVolunteerModel model)
    {
        if (await _volunteerManager.FindByEmailAsync(model.Email) != null)
            return BadRequest(new ApiResponse(400, "It seems this email is already in use. Please try another one."));

        if (!model.HasAcceptedTerms)
            return BadRequest(new ApiResponse(400, "Please accept the terms and conditions to proceed."));

        var result = await _authService.RegisterVolunteerAsync(model);

        if (result.RefreshToken != null) SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
        return Ok(result);
    }

    /// <summary>
    /// Registers a new charity.
    /// </summary>
    /// <param name="model">The registration model containing charity data.</param>
    /// <returns>An IActionResult indicating the result of the registration.</returns>
    [HttpPost("register-charity")]
    public async Task<IActionResult> RegisterCharity([FromBody] RegisterCharityModel model)
    {
        if (await _charityManager.FindByEmailAsync(model.Email) != null)
            return BadRequest(new ApiResponse(400, "This email is already registered. Please choose a different one."));

        if (!model.HasAcceptedTerms)
            return BadRequest(new ApiResponse(400, "You need to accept the terms and conditions before registering."));

        var result = await _authService.RegisterCharityAsync(model);

        if (!result.IsAuthenticated)
            return BadRequest(new ApiResponse(400, result.Message)); // Consider refining the message here too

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
        var result = await _authService.LoginAsync(model);

        if (!result.IsAuthenticated)
            return BadRequest(new ApiResponse(400,
                "Invalid credentials. Please check your email and password and try again."));

        if (!string.IsNullOrEmpty(result.RefreshToken))
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

        return Ok(result);
    }

    /// <summary>
    /// Refreshes the user's token using the refresh token from cookies.
    /// </summary>
    /// <returns>An IActionResult indicating the result of the token refresh.</returns>
    [HttpGet("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        var result = await _authService.RefreshTokenAsync(refreshToken);

        if (!result.IsAuthenticated)
            return BadRequest(new ApiResponse(400, result.Message)); // Consider refining the message here too

        if (result.RefreshToken != null) SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);
        return Ok(result);
    }

    /// <summary>
    /// Refreshes the user's token using a provided refresh token.
    /// </summary>
    /// <param name="refreshToken">The refresh token to use for refreshing.</param>
    /// <returns>An IActionResult indicating the result of the token refresh.</returns>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
    {
        var result = await _authService.RefreshTokenAsync(refreshToken);

        if (!result.IsAuthenticated)
            return BadRequest(new ApiResponse(400, result.Message)); // Consider refining the message here too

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

        var result = await _authService.RevokeTokenAsync(token);

        if (!result)
            return BadRequest(new ApiResponse(400, "The provided token is invalid. Please try again."));

        return Ok();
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
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email == null) return Unauthorized(new ApiResponse(401, "You need to log in to change your password."));

        var result = await _authService.ChangePasswordAsync(email, password.CurrentPassword, password.NewPassword);

        if (result.Succeeded)
            return Ok(new ApiResponse(200, "Your password has been successfully updated."));

        return BadRequest(new ApiResponse(400,
            "We couldn't change your password. Please check your current password and try again."));
    }

    /// <summary>
    /// Requests a password reset by sending an OTP to the specified email.
    /// </summary>
    /// <param name="email">The email address of the user requesting a password reset.</param>
    /// <returns>An IActionResult indicating the result of the operation.</returns>
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new ApiResponse(400, "Please provide an email address."));
        }

        var success = await _authService.RequestPasswordResetAsync(email);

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

        var success = await _authService.VerifyOtpAndResetPasswordAsync(model.Email, model.Otp, model.NewPassword);
        if (!success)
            return BadRequest(new ApiResponse(400, "The OTP or email you provided is incorrect. Please try again."));

        return Ok(new ApiResponse(200,
            "Your password has been successfully reset. You can now log in with your new password."));
    }

    /// <summary>
    /// Gets the current authenticated user.
    /// </summary>
    /// <returns>An ActionResult containing the current user data.</returns>
    [Authorize]
    [HttpGet("current-user")]
    public async Task<ActionResult> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email == null) return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var user = await _authService.GetCurrentUserAsync(email);
        if (user == null)
            return NotFound(new ApiResponse(404, "We couldn't find your account. Please try logging in again."));

        return Ok(user);
    }

    /// <summary>
    /// Gets a secret message for the authenticated user.
    /// </summary>
    /// <returns>An IActionResult containing a secret message for the user.</returns>
    [Authorize]
    [HttpGet("secret")]
    public IActionResult GetSecret()
    {
        var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        var subject = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

        return Ok(new { message = $"Hello, {subject}. You are authorized to view this secret!" });
    }

    /// <summary>
    /// Retrieves the profile information of the authenticated user.
    /// </summary>
    /// <returns>
    /// An <see cref="IActionResult"/> containing the user's profile information 
    /// or an appropriate error response if the user is not authorized or not found.
    /// </returns>
    /// <response code="200">Returns the user's profile information.</response>
    /// <response code="401">Unauthorized access if the user is not logged in.</response>
    /// <response code="404">If the user is not found.</response>
    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetUserProfile()
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrEmpty(userEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var user = await _accountManager.FindByEmailAsync(userEmail);

        if (user == null) return NotFound(new ApiResponse(404, "User not found."));

        var userInfo = new ProfileInfo()
        {
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            Description = user.Description,
            UserName = user.UserName
        };

        return Ok(userInfo);
    }

    /// <summary>
    /// Updates the profile information of the authenticated user.
    /// </summary>
    /// <param name="info">The new profile information to update.</param>
    /// <returns>
    /// An <see cref="IActionResult"/> indicating the success or failure of the update operation.
    /// </returns>
    /// <response code="200">Profile updated successfully.</response>
    /// <response code="400">If the provided email, username, or phone number is already in use.</response>
    /// <response code="401">Unauthorized access if the user is not logged in.</response>
    /// <response code="404">If the user is not found.</response>
// [HttpPut("profile")]
// [Authorize]
// public async Task<IActionResult> UpdateUserProfile([FromForm] ProfileInfo info)
// {
//     var userEmail = User.FindFirstValue(ClaimTypes.Email);
//
//     if (string.IsNullOrEmpty(userEmail))
//         return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));
//
//     var user = await _accountManager.FindByEmailAsync(userEmail);
//     if (user == null) return NotFound(new ApiResponse(404, "User not found."));
//
//     // تحقق إذا كان البريد الإلكتروني المدخل يختلف عن البريد الإلكتروني الخاص بالمستخدم
//     if (!string.Equals(user.Email, info.Email, StringComparison.OrdinalIgnoreCase) && await EmailExists(info.Email))
//     {
//         return BadRequest(new ApiResponse(400, "It seems this email is already in use by another user. Please try another one."));
//     }
//
//     // تحقق من وجود اسم المستخدم ورقم الهاتف
//     if (await UsernameExists(info.UserName) && !string.Equals(user.UserName, info.UserName, StringComparison.OrdinalIgnoreCase))
//         return BadRequest(new ApiResponse(400, "It seems this userName is already in use. Please try another one."));
//
//     if (await PhoneNumberExists(info.PhoneNumber) && !string.Equals(user.PhoneNumber, info.PhoneNumber, StringComparison.OrdinalIgnoreCase))
//         return BadRequest(new ApiResponse(400, "It seems this phoneNumber is already in use. Please try another one."));
//
//     // تحديث بيانات المستخدم
//     user.FullName = info.FullName;
//     user.Email = info.Email;  // تحديث البريد الإلكتروني إذا كان مختلفًا
//     user.PhoneNumber = info.PhoneNumber;
//     user.Address = info.Address;
//     user.Description = info.Description;
//     user.UserName = info.UserName;
//
//     // التعامل مع الصورة
//     if (info.PictureImage != null)
//     {
//         var profileUrl = await SaveProfile(info.PictureImage);
//         if (!string.IsNullOrEmpty(profileUrl))
//         {
//             user.PictureImageUrl = profileUrl;
//         }
//     }
//
//     var result = await _accountManager.UpdateAsync(user);
//     if (result.Succeeded)
//         return Ok(new ApiResponse(200, "Profile updated successfully."));
//
//     return BadRequest(new ApiResponse(400, "Failed to update profile."));
// }

    // private async Task<bool> EmailExists(string email) =>
    //     await _accountManager.FindByEmailAsync(email) != null;
    //
    // private async Task<bool> UsernameExists(string username) =>
    //     await _accountManager.FindByNameAsync(username) != null;
    //
    // private async Task<bool> PhoneNumberExists(string phoneNumber) =>
    //     await _accountManager.Users.AnyAsync(u => u.PhoneNumber == phoneNumber);
    //
    // private async Task<string> SaveProfile(IFormFile? profile)
    // {
    //     if (profile == null || profile.Length == 0)
    //         return string.Empty;
    //
    //     var profileName = $"{Guid.NewGuid()}{Path.GetExtension(profile.FileName)}";
    //     var path = Path.Combine(_imagesPath, profileName); // المسار المحلي
    //
    //     try
    //     {
    //         var directory = Path.GetDirectoryName(path);
    //         if (directory != null && !Directory.Exists(directory))
    //         {
    //             Directory.CreateDirectory(directory);
    //         }
    //
    //         await using var stream = new FileStream(path, FileMode.Create);
    //         await profile.CopyToAsync(stream);
    //
    //         // تكوين عنوان URL للصورة بناءً على مسارها
    //         var imageUrl = $"/images/{profileName}"; // تأكد من أن المسار يتطابق مع إعدادات السيرفر
    //
    //         return imageUrl;
    //     }
    //     catch (Exception ex)
    //     {
    //         // يمكنك تسجيل الاستثناء هنا إذا كان ذلك مناسبًا
    //         return string.Empty;
    //     }
    // }
    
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