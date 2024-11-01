using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core;
using Core.Entities;
using Core.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

public class AuthService : IAuthService
{
    private readonly IOptions<JWT> _jwt;

    public AuthService(IOptions<JWT> jwt)
    {
        _jwt = jwt;
    }

    public async Task<string> CreateJwtToken(Charity charity)
    {
        return await GenerateJwtToken(charity.UserName, charity.Email, charity.Id, "Charity");
    }

    public async Task<string> CreateJwtToken(Volunteer volunteer)
    {
        return await GenerateJwtToken(volunteer.UserName, volunteer.Email, volunteer.Id, "Volunteer");
    }

    private async Task<string> GenerateJwtToken(string userName, string email, string userId, string role)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim("uid", userId),
            new Claim("role", role)
        };

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Value.Key));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        var jwtSecurityToken = new JwtSecurityToken(
            issuer: _jwt.Value.Issuer,
            audience: _jwt.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(_jwt.Value.DurationInDays),
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    }
}