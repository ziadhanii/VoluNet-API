using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Core;
using Core.Entities;
using Core.Interfaces;
using Core.Models.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<Volunteer> _volunteerManager;
    private readonly UserManager<Charity> _charityManager;
    private readonly UserManager<Account> _accountManager;
    private readonly IEmailService _emailService;
    private readonly IOTPService _otpService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<Volunteer> volunteerManager,
        UserManager<Charity> charityManager,
        UserManager<Account> accountManager,
        IOptions<JwtSettings> jwt,
        IEmailService emailService,
        IOTPService otpService)
    {
        _volunteerManager = volunteerManager;
        _charityManager = charityManager;
        _accountManager = accountManager;
        _emailService = emailService;
        _otpService = otpService;
        _jwtSettings = jwt.Value;
    }

    public async Task<AuthModelToReturn> RegisterVolunteerAsync(RegisterVolunteerModel model)
    {
        var volunteer = new Volunteer()
        {
            FullName = model.DisplayName,
            UserName = model.Email.Split('@')[0],
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            HasAcceptedTerms = model.HasAcceptedTerms
        };
        await _volunteerManager.CreateAsync(volunteer, model.Password);
        await _volunteerManager.AddToRoleAsync(volunteer, Roles.Volunteer);
        return await GenerateAuthModel(volunteer);
    }

    public async Task<AuthModelToReturn> RegisterCharityAsync(RegisterCharityModel model)
    {
        var charity = new Charity()
        {
            FullName = model.CharityName,
            UserName = model.Email.Split('@')[0],
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            FacebookLink = model.FacebookLink,
            InstagramLink = model.InstagramLink,
            WebsiteUrl = model.WebsiteUrl,
            Address = model.Address,
            RegistrationNumber = model.RegistrationNumber,
            HasAcceptedTerms = model.HasAcceptedTerms
        };
        var result = await _charityManager.CreateAsync(charity, model.Password);

        if (!result.Succeeded)
        {
            return new AuthModelToReturn { Message = string.Join(", ", result.Errors.Select(e => e.Description)) };
        }

        await _charityManager.AddToRoleAsync(charity, Roles.Charity);
        return await GenerateAuthModel(charity);
    }

    public async Task<AuthModelToReturn> LoginAsync(LoginModel model)
    {
        var user = await _accountManager.FindByEmailAsync(model.Email);
        if (user == null || !await _accountManager.CheckPasswordAsync(user, model.Password))
            return new AuthModelToReturn { Message = "Email or Password is incorrect!" };

        return await GenerateAuthModel(user);
    }


    public async Task<AuthModelToReturn> RefreshTokenAsync(string token)
    {
        var authModel = new AuthModelToReturn();

        var user = await _accountManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null)
        {
            authModel.Message = "Invalid token";
            return authModel;
        }

        var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

        if (!refreshToken.IsActive)
        {
            authModel.Message = "Inactive token";
            return authModel;
        }

        refreshToken.RevokedOn = DateTime.UtcNow;

        var newRefreshToken = GenerateRefreshToken();
        user.RefreshTokens.Add(newRefreshToken);
        await _accountManager.UpdateAsync(user);

        var jwtToken = await CreateJwtToken(user);
        authModel.IsAuthenticated = true;
        authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        authModel.Email = user.Email;
        authModel.FullName = user.UserName;
        var roles = await _accountManager.GetRolesAsync(user);
        authModel.Role = roles.FirstOrDefault();
        authModel.RefreshToken = newRefreshToken.Token;
        authModel.RefreshTokenExpiration = newRefreshToken.ExpiresOn;

        return authModel;
    }

    public async Task<bool> RevokeTokenAsync(string token)
    {
        var user = await _accountManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null)
            return false;

        var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

        if (!refreshToken.IsActive)
            return false;

        refreshToken.RevokedOn = DateTime.UtcNow;

        await _accountManager.UpdateAsync(user);

        return true;
    }

    public async Task<IdentityResult> ChangePasswordAsync(string email, string currentPassword, string newPassword)
    {
        var user = await _accountManager.FindByEmailAsync(email);
        if (user == null) return IdentityResult.Failed(new IdentityError { Description = "User not found." });

        return await _accountManager.ChangePasswordAsync(user, currentPassword, newPassword);
    }

    public async Task<AuthModelToReturn> GetCurrentUserAsync(string email)
    {
        var user = await _accountManager.FindByEmailAsync(email);
        if (user == null) return null;

        return await GenerateAuthModel(user);
    }

    public async Task<bool> RequestPasswordResetAsync(string email)
    {
        var user = await _accountManager.FindByEmailAsync(email);
        if (user == null) return false;

        var otp = await _otpService.GenerateOtpAsync(email);
        await _emailService.SendOtpEmailAsync(email, otp);

        return true;
    }

    public async Task<bool> VerifyOtpAndResetPasswordAsync(string email, string otp, string newPassword)
    {
        if (!await _otpService.VerifyOtpAsync(email, otp)) return false;

        var user = await _accountManager.FindByEmailAsync(email);
        if (user == null) return false;

        var resetToken = await _accountManager.GeneratePasswordResetTokenAsync(user);
        var result = await _accountManager.ResetPasswordAsync(user, resetToken, newPassword);

        return result.Succeeded;
    }


    private RefreshToken GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var generator = RandomNumberGenerator.Create();
        generator.GetBytes(randomNumber);

        return new RefreshToken
        {
            Token = Convert.ToBase64String(randomNumber),
            ExpiresOn = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDurationInDays),
            CreatedOn = DateTime.UtcNow
        };
    }

    private async Task<AuthModelToReturn> GenerateAuthModel(Account account)
    {
        account.RefreshTokens = account.RefreshTokens
            .Where(t => t.IsActive)
            .ToList();

        var token = await CreateJwtToken(account);
        var refreshToken = GenerateRefreshToken();
        account.RefreshTokens ??= [];
        account.RefreshTokens.Add(refreshToken);
        await _accountManager.UpdateAsync(account);

        return new AuthModelToReturn
        {
            IsAuthenticated = true,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = account.Email,
            FullName = account.FullName,
            ExpiresOn = token.ValidTo,
            Role = (await _accountManager.GetRolesAsync(account)).FirstOrDefault(),
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiration = refreshToken.ExpiresOn
        };
    }


    private async Task<JwtSecurityToken> CreateJwtToken(Account account)
    {
        var userClaims = await _accountManager.GetClaimsAsync(account);
        var role = await _accountManager.GetRolesAsync(account);
        var roleClaims = role.Select(role => new Claim("role", role));

        var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, account.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, account.Email),
                new Claim("uid", account.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        return new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
            signingCredentials: signingCredentials);
    }
}