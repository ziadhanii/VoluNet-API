namespace Infrastructure.Services;

public class TokenService(UserManager<AppUser> accountManager, IOptions<JwtSettings> jwt) : ITokenService
{
    private readonly JwtSettings _jwtSettings = jwt.Value;

    public async Task<AuthResponse> IssueAsync(AppUser account)
    {
        account.RefreshTokens = account.RefreshTokens
            .Where(token => token.IsActive)
            .ToList();

        var accessToken = await CreateJwtTokenAsync(account);
        var refreshToken = GenerateRefreshToken();
        account.RefreshTokens.Add(refreshToken);
        await accountManager.UpdateAsync(account);

        return await BuildResponseAsync(account, accessToken, accessToken.ValidTo, refreshToken);
    }

    public async Task<Result<AuthResponse>> RefreshAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return Result.Failure<AuthResponse>(AuthErrors.InvalidToken);

        var account = await FindByRefreshTokenAsync(token);
        if (account is null)
            return Result.Failure<AuthResponse>(new Error("Auth.RefreshFailed", "Invalid token", 400));

        var refreshToken = account.RefreshTokens.Single(stored => stored.Token == token);
        if (!refreshToken.IsActive)
            return Result.Failure<AuthResponse>(new Error("Auth.RefreshFailed", "Inactive token", 400));

        refreshToken.RevokedOn = DateTime.UtcNow;

        var newRefreshToken = GenerateRefreshToken();
        account.RefreshTokens.Add(newRefreshToken);
        await accountManager.UpdateAsync(account);

        var accessToken = await CreateJwtTokenAsync(account);

        return Result.Success(await BuildResponseAsync(account, accessToken,
            DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays), newRefreshToken));
    }

    public async Task<Result> RevokeAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return Result.Failure(AuthErrors.InvalidToken);

        var account = await FindByRefreshTokenAsync(token);
        if (account is null)
            return Result.Failure(AuthErrors.InvalidToken);

        var refreshToken = account.RefreshTokens.Single(stored => stored.Token == token);
        if (!refreshToken.IsActive)
            return Result.Failure(AuthErrors.InvalidToken);

        refreshToken.RevokedOn = DateTime.UtcNow;
        await accountManager.UpdateAsync(account);

        return Result.Success();
    }

    private async Task<AppUser?> FindByRefreshTokenAsync(string token)
        => await accountManager.Users
            .SingleOrDefaultAsync(account => account.RefreshTokens.Any(stored => stored.Token == token));

    private async Task<AuthResponse> BuildResponseAsync(AppUser account, JwtSecurityToken accessToken,
        DateTime expiresOn, RefreshToken refreshToken)
    {
        var roles = await accountManager.GetRolesAsync(account);

        return new AuthResponse
        {
            IsAuthenticated = true,
            Token = new JwtSecurityTokenHandler().WriteToken(accessToken),
            Email = account.Email,
            FullName = account.FullName,
            Role = roles.FirstOrDefault(),
            ExpiresOn = expiresOn,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiration = refreshToken.ExpiresOn
        };
    }

    private async Task<JwtSecurityToken> CreateJwtTokenAsync(AppUser account)
    {
        var userClaims = await accountManager.GetClaimsAsync(account);
        var roleClaims = (await accountManager.GetRolesAsync(account))
            .Select(role => new Claim("role", role));

        var claims = new[]
            {
                new Claim("uid", account.Id),
                new Claim(ClaimTypes.NameIdentifier, account.Id),
                new Claim("FullName", account.FullName),
                new Claim("UserName", account.UserName),
                new Claim("Email", account.Email),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim("Jti", Guid.NewGuid().ToString())
            }
            .Union(userClaims)
            .Union(roleClaims);

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        return new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays),
            signingCredentials: signingCredentials);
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
}
