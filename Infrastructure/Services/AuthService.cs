using Facebook;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> accountManager,
    IOptions<JwtSettings> jwt,
    IEmailService emailService,
    IOTPService otpService,
    IConfiguration config,
    ILogger<AuthService> logger,
    INotificationDispatcher notificationDispatcher,
    IImageService imageService,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwt.Value;

    public async Task<Result<AuthResponse>> RegisterVolunteerAsync(RegisterVolunteerRequest model)
    {
        if (await EmailIsTakenAsync(model.Email))
            return Result.Failure<AuthResponse>(AuthErrors.EmailAlreadyInUse);

        if (!model.HasAcceptedTerms)
            return Result.Failure<AuthResponse>(AuthErrors.TermsNotAccepted);

        var user = mapper.Map<AppUser>(model);

        var result = await accountManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return Result.Failure<AuthResponse>(new Error("Auth.RegistrationFailed",
                string.Join(", ", result.Errors.Select(e => e.Description)), 400));
        }

        await accountManager.AddToRoleAsync(user, Roles.Volunteer);

        await unitOfWork.Repository<Volunteer>().AddAsync(new Volunteer { Id = user.Id, Governorate = model.Governorate });
        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            user.Id,
            "أهلاً بك في تطوعي",
            $"أهلاً {user.FullName}، تم إنشاء حسابك بنجاح. ابدأ بالتقديم على الفرص القريبة منك.",
            ReceiverName: user.FullName) { Category = NotificationCategory.Account });

        await SendVerificationCodeAsync(user);

        return Result.Success(await GenerateAuthModel(user));
    }

    public async Task<Result<AuthResponse>> RegisterCharityAsync(RegisterCharityRequest model)
    {
        if (await EmailIsTakenAsync(model.Email))
            return Result.Failure<AuthResponse>(AuthErrors.EmailAlreadyInUse);

        if (!model.HasAcceptedTerms)
            return Result.Failure<AuthResponse>(AuthErrors.TermsNotAccepted);

        var user = mapper.Map<AppUser>(model);
        var result = await accountManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            return Result.Failure<AuthResponse>(new Error("Auth.RegistrationFailed",
                string.Join(", ", result.Errors.Select(e => e.Description)), 400));
        }

        await accountManager.AddToRoleAsync(user, Roles.Charity);

        await unitOfWork.Repository<Charity>().AddAsync(new Charity
        {
            Id = user.Id,
            FacebookLink = model.FacebookLink,
            InstagramLink = model.InstagramLink,
            WebsiteUrl = model.WebsiteUrl,
            RegistrationNumber = model.RegistrationNumber
        });
        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            user.Id,
            "أهلاً بك في تطوعي",
            $"أهلاً {user.FullName}، تم إنشاء حساب الجمعية. انشر أول فرصة تطوع لتبدأ.",
            ReceiverName: user.FullName) { Category = NotificationCategory.Account });

        await SendVerificationCodeAsync(user);

        return Result.Success(await GenerateAuthModel(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest model)
    {
        var user = await accountManager.FindByEmailAsync(model.Email);
        if (user == null || !await accountManager.CheckPasswordAsync(user, model.Password))
            return Result.Failure<AuthResponse>(AuthErrors.InvalidCredentials);

        return Result.Success(await GenerateAuthModel(user));
    }

    public async Task<Result<AuthResponse>> LoginWithGoogleAsync(string idToken)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken);

        if (payload == null)
            return Result.Failure<AuthResponse>(AuthErrors.InvalidExternalToken);

        var account = await FindOrCreateAccountAsync(payload.Email, payload.Name, payload.Picture);
        return Result.Success(await GenerateAuthModel(account));
    }

    public async Task<Result<AuthResponse>> LoginWithFacebookAsync(string accessToken)
    {
        var fbClient = new FacebookClient(accessToken);
        dynamic userInfo = await fbClient.GetTaskAsync("me?fields=id,name,email,picture");
        var email = userInfo.email;
        var profileImageUrl = userInfo.picture?.data?.url;

        if (string.IsNullOrEmpty(email))
            return Result.Failure<AuthResponse>(AuthErrors.ExternalEmailMissing);

        var account = await FindOrCreateAccountAsync(email, userInfo.name, profileImageUrl);

        return Result.Success(await GenerateAuthModel(account));
    }

    public async Task<Result<AuthResponse>> LoginWithTwitterAsync(string accessToken, string accessTokenSecret)
    {
        try
        {
            var consumerKey = config["Authentication:Twitter:ConsumerKey"];
            var consumerSecret = config["Authentication:Twitter:ConsumerSecret"];

            var appCredentials = new TwitterCredentials(consumerKey, consumerSecret, accessToken, accessTokenSecret);
            var userClient = new Tweetinvi.TwitterClient(appCredentials);

            var twitterUser = await userClient.Users.GetAuthenticatedUserAsync();

            if (twitterUser == null)
                return Result.Failure<AuthResponse>(AuthErrors.InvalidExternalToken);

            var email = twitterUser.Email;
            var profileImageUrl = twitterUser.ProfileImageUrl;

            if (string.IsNullOrEmpty(email))
                return Result.Failure<AuthResponse>(AuthErrors.ExternalEmailMissing);

            var account = await FindOrCreateAccountAsync(email, twitterUser.Name, profileImageUrl);

            return Result.Success(await GenerateAuthModel(account));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Twitter sign-in failed.");
            return Result.Failure<AuthResponse>(AuthErrors.ExternalLoginFailed);
        }
    }

    public async Task<Result<AuthResponse>> GetCurrentUserAsync(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<AuthResponse>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure<AuthResponse>(AuthErrors.UserNotFound);

        return Result.Success(await GenerateAuthModel(user));
    }

    public async Task<Result<List<VolunteerResponse>>> GetAllVolunteersAsync()
    {
        var volunteers = await unitOfWork.Repository<Volunteer>()
            .GetAllWithSpecAsync(new VolunteersWithUserSpecification());

        return Result.Success(mapper.Map<List<VolunteerResponse>>(volunteers));
    }

    public async Task<Result> ChangePasswordAsync(string? email, ChangePasswordRequest request)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        var result = await accountManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        return result.Succeeded ? Result.Success() : Result.Failure(AuthErrors.PasswordChangeFailed);
    }

    public async Task<Result> RequestPasswordResetAsync(string email)
    {
        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        var otp = await otpService.GenerateOtpAsync(email);
        if (otp.IsFailure)
            return Result.Failure(otp.Error);

        var sent = await emailService.SendOtpEmailAsync(email, otp.Value);
        return sent.IsFailure ? Result.Failure(sent.Error) : Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest model)
    {
        var verified = await otpService.VerifyOtpAsync(model.Email, model.Otp);
        if (verified.IsFailure)
            return Result.Failure(verified.Error);

        var user = await accountManager.FindByEmailAsync(model.Email);
        if (user == null)
            return Result.Failure(AuthErrors.InvalidOtp);

        var resetToken = await accountManager.GeneratePasswordResetTokenAsync(user);
        var result = await accountManager.ResetPasswordAsync(user, resetToken, model.NewPassword);

        return result.Succeeded ? Result.Success() : Result.Failure(AuthErrors.InvalidOtp);
    }

    public async Task<Result> VerifyOtpAsync(string email, string otp)
        => await otpService.VerifyOtpAsync(email, otp);

    public async Task<Result> VerifyEmailAsync(string email, string otp)
    {
        var verified = await otpService.VerifyOtpAsync(email, otp);
        if (verified.IsFailure)
            return Result.Failure(verified.Error);

        var user = await accountManager.FindByEmailAsync(email);
        if (user is null)
            return Result.Failure(AuthErrors.UserNotFound);

        if (user.EmailConfirmed)
            return Result.Success();

        user.EmailConfirmed = true;
        var result = await accountManager.UpdateAsync(user);

        return result.Succeeded ? Result.Success() : Result.Failure(AuthErrors.InvalidOtp);
    }

    public async Task<Result> ResendVerificationCodeAsync(string email)
    {
        var user = await accountManager.FindByEmailAsync(email);
        if (user is null)
            return Result.Failure(AuthErrors.UserNotFound);

        if (user.EmailConfirmed)
            return Result.Success();

        return await SendVerificationCodeAsync(user);
    }

    private async Task<Result> SendVerificationCodeAsync(AppUser user)
    {
        if (user.Email is null || user.EmailConfirmed)
            return Result.Success();

        var otp = await otpService.GenerateOtpAsync(user.Email);
        if (otp.IsFailure)
            return Result.Failure(otp.Error);

        return await emailService.SendOtpEmailAsync(user.Email, otp.Value);
    }

    public async Task<Result> DeleteAccountAsync(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null) return Result.Failure(AuthErrors.UserNotFound);

        
        
        var roles = await accountManager.GetRolesAsync(user);
        if (roles.Contains(Roles.Volunteer))
        {
            await DeleteVolunteerRelatedData(user.Id);

            var volunteer = await unitOfWork.Repository<Volunteer>()
                .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(user.Id));

            if (volunteer != null)
                unitOfWork.Repository<Volunteer>().Delete(volunteer);
        }
        else if (roles.Contains(Roles.Charity))
        {
            await DeleteCharityRelatedData(user.Id);

            var charity = await unitOfWork.Repository<Charity>()
                .GetEntityByIdWithSpecAsync(new CharityByIdSpecification(user.Id));

            if (charity != null)
                unitOfWork.Repository<Charity>().Delete(charity);
        }

        await accountManager.DeleteAsync(user);
        return Result.Success();
    }

    private async Task DeleteVolunteerRelatedData(string volunteerId)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            unitOfWork.Repository<Notification>().RemoveRange(
                await unitOfWork.Repository<Notification>()
                    .GetAllWithSpecAsync(new NotificationsByReceiverSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerDailyTask>().RemoveRange(
                await unitOfWork.Repository<VolunteerDailyTask>()
                    .GetAllWithSpecAsync(new VolunteerDailyTasksByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerReward>().RemoveRange(
                await unitOfWork.Repository<VolunteerReward>()
                    .GetAllWithSpecAsync(new VolunteerRewardsByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerInCharity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInCharity>()
                    .GetAllWithSpecAsync(new VolunteerInCharityByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerInOpportunity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInOpportunity>()
                    .GetAllWithSpecAsync(new VolunteerInOpportunityByVolunteerSpecification(volunteerId)));

            var attendances = await unitOfWork.Repository<Attendance>()
                .GetAllWithSpecAsync(new AttendancesWithProofsByVolunteerSpecification(volunteerId));

            foreach (var proof in attendances.SelectMany(attendance => attendance.Proofs))
                await imageService.DeleteAsync(proof.ImageUrl);

            unitOfWork.Repository<Attendance>().RemoveRange(attendances);

            await unitOfWork.CompleteAsync();
        });
    }

    private async Task DeleteCharityRelatedData(string charityId)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            unitOfWork.Repository<Notification>().RemoveRange(
                await unitOfWork.Repository<Notification>()
                    .GetAllWithSpecAsync(new NotificationsBySenderSpecification(charityId)));

            var opportunities = await unitOfWork.Repository<Opportunity>()
                .GetAllWithSpecAsync(new OpportunitiesByCharitySpecification(charityId));

            foreach (var opportunity in opportunities)
            {
                unitOfWork.Repository<VolunteerInOpportunity>().RemoveRange(
                    await unitOfWork.Repository<VolunteerInOpportunity>()
                        .GetAllWithSpecAsync(
                            new VolunteerInOpportunityByOpportunitySpecification(opportunity.Id)));
            }

            unitOfWork.Repository<Opportunity>().RemoveRange(opportunities);

            unitOfWork.Repository<VolunteerInCharity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInCharity>()
                    .GetAllWithSpecAsync(new VolunteerInCharityByCharitySpecification(charityId)));

            unitOfWork.Repository<Attendance>().RemoveRange(
                await unitOfWork.Repository<Attendance>()
                    .GetAllWithSpecAsync(new AttendancesByCharitySpecification(charityId)));

            await unitOfWork.CompleteAsync();
        });
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return Result.Failure<AuthResponse>(AuthErrors.InvalidToken);

        var authModel = new AuthResponse();

        var user = await accountManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null)
            return Result.Failure<AuthResponse>(new Error("Auth.RefreshFailed", "Invalid token", 400));

        var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

        if (!refreshToken.IsActive)
            return Result.Failure<AuthResponse>(new Error("Auth.RefreshFailed", "Inactive token", 400));

        refreshToken.RevokedOn = DateTime.UtcNow;

        var newRefreshToken = GenerateRefreshToken();
        user.RefreshTokens.Add(newRefreshToken);
        await accountManager.UpdateAsync(user);

        var jwtToken = await CreateJwtToken(user);
        authModel.IsAuthenticated = true;
        authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        authModel.Email = user.Email;
        authModel.FullName = user.UserName;
        var roles = await accountManager.GetRolesAsync(user);
        authModel.Role = roles.FirstOrDefault();
        authModel.ExpiresOn = DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays);
        authModel.RefreshToken = newRefreshToken.Token;

        authModel.RefreshTokenExpiration = newRefreshToken.ExpiresOn;

        return Result.Success(authModel);
    }

    public async Task<Result> RevokeTokenAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return Result.Failure(AuthErrors.InvalidToken);

        var user = await accountManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null)
            return Result.Failure(AuthErrors.InvalidToken);

        var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

        if (!refreshToken.IsActive)
            return Result.Failure(AuthErrors.InvalidToken);

        refreshToken.RevokedOn = DateTime.UtcNow;

        await accountManager.UpdateAsync(user);

        return Result.Success();
    }

    private async Task<JwtSecurityToken> CreateJwtToken(AppUser account)
    {
        var userClaims = await accountManager.GetClaimsAsync(account);
        var role = await accountManager.GetRolesAsync(account);
        var roleClaims = role.Select(role => new Claim("role", role));

        var claims = new[]
            {
                new Claim("uid", account.Id),
                new Claim(ClaimTypes.NameIdentifier, account.Id),
                new Claim("FullName", account.FullName),
                new Claim("UserName", account.UserName),
                new Claim("Email", account.Email),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim("Jti", Guid.NewGuid().ToString()),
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

    private async Task<AuthResponse> GenerateAuthModel(AppUser account)
    {
        account.RefreshTokens = account.RefreshTokens
            .Where(t => t.IsActive)
            .ToList();

        var token = await CreateJwtToken(account);
        var refreshToken = GenerateRefreshToken();
        if (account.RefreshTokens == null)
        {
            account.RefreshTokens = new List<RefreshToken>();
        }

        account.RefreshTokens.Add(refreshToken);
        await accountManager.UpdateAsync(account);

        return new AuthResponse
        {
            IsAuthenticated = true,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = account.Email,
            FullName = account.FullName,
            ExpiresOn = token.ValidTo,
            Role = (await accountManager.GetRolesAsync(account)).FirstOrDefault(),
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiration = refreshToken.ExpiresOn
        };
    }

    
    
    
    
    
    private async Task<bool> EmailIsTakenAsync(string email)
        => await unitOfWork.Repository<AppUser>()
               .GetCountWithSpecAsync(new UserByEmailIgnoringFiltersSpecification(email)) > 0;

    private async Task<AppUser> FindOrCreateAccountAsync(string email, string fullName, string profileImageUrl = null)
    {
        var account = await accountManager.FindByEmailAsync(email);
        if (account != null) return account;

        account = new AppUser
        {
            FullName = fullName,
            UserName = email.Split('@')[0],
            Email = email,
            PictureUrl = profileImageUrl,
            HasAcceptedTerms = true
        };
        await accountManager.CreateAsync(account);
        await accountManager.AddToRoleAsync(account, Roles.Volunteer);

        await unitOfWork.Repository<Volunteer>().AddAsync(new Volunteer { Id = account.Id });
        await unitOfWork.CompleteAsync();

        return account;
    }
}