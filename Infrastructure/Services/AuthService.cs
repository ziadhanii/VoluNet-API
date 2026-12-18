using Core.Errors;
using Facebook;


namespace Infrastructure.Services;

public class AuthService(
    UserManager<Volunteer> volunteerManager,
    UserManager<Charity> charityManager,
    UserManager<Account> accountManager,
    IOptions<JwtSettings> jwt,
    IEmailService emailService,
    IOTPService otpService,
    IConfiguration config,
    Taw3nyContext dbContext)
    : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwt.Value;

    public async Task<Result<AuthResponse>> RegisterVolunteerAsync(RegisterVolunteerRequest model)
    {
        if (await volunteerManager.FindByEmailAsync(model.Email) != null)
            return Result.Failure<AuthResponse>(AuthErrors.EmailAlreadyInUse);

        if (!model.HasAcceptedTerms)
            return Result.Failure<AuthResponse>(AuthErrors.TermsNotAccepted);

        var volunteer = new Volunteer()
        {
            FullName = model.DisplayName,
            UserName = model.Email.Split('@')[0],
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            HasAcceptedTerms = model.HasAcceptedTerms,

            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender,
            Governorate = model.Governorate,
            City = model.City,
            Bio = model.Bio,
            FacebookProfile = model.FacebookProfile,
            WhatsAppNumber = model.WhatsAppNumber,
            Education = model.Education,
            AvailableVolunteeringHours = model.AvailableVolunteeringHours,
            Interests = model.Interests ?? new List<InterestType>(),
            Skills = model.Skills ?? new List<SkillType>()
        };

        var result = await volunteerManager.CreateAsync(volunteer, model.Password);
        if (!result.Succeeded)
        {
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        await volunteerManager.AddToRoleAsync(volunteer, Roles.Volunteer);
        return Result.Success(await GenerateAuthModel(volunteer));
    }

    public async Task<Result<AuthResponse>> RegisterCharityAsync(RegisterCharityRequest model)
    {
        if (await charityManager.FindByEmailAsync(model.Email) != null)
            return Result.Failure<AuthResponse>(AuthErrors.EmailAlreadyInUse);

        if (!model.HasAcceptedTerms)
            return Result.Failure<AuthResponse>(AuthErrors.TermsNotAccepted);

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
        var result = await charityManager.CreateAsync(charity, model.Password);

        if (!result.Succeeded)
        {
            return Result.Failure<AuthResponse>(new Error("Auth.RegistrationFailed",
                string.Join(", ", result.Errors.Select(e => e.Description)), 400));
        }

        await charityManager.AddToRoleAsync(charity, Roles.Charity);
        return Result.Success(await GenerateAuthModel(charity));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest model)
    {
        var user = await accountManager.FindByEmailAsync(model.Email);
        if (user == null || !await accountManager.CheckPasswordAsync(user, model.Password))
            return Result.Failure<AuthResponse>(AuthErrors.InvalidCredentials);

        return Result.Success(await GenerateAuthModel(user));
    }

    public async Task<AuthResponse> LoginWithGoogleAsync(string idToken)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken);

        if (payload == null)
            throw new Exception("Invalid Google ID Token");


        var profileImageUrl = payload.Picture;
        var account = await FindOrCreateAccountAsync(payload.Email, payload.Name, profileImageUrl);
        return await GenerateAuthModel(account);
    }

    public async Task<AuthResponse> LoginWithFacebookAsync(string accessToken)
    {
        var fbClient = new FacebookClient(accessToken);
        dynamic userInfo = await fbClient.GetTaskAsync("me?fields=id,name,email,picture");
        var email = userInfo.email;
        var profileImageUrl = userInfo.picture?.data?.url;

        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentNullException(nameof(email), "Email cannot be null or empty.");
        }

        var account = await FindOrCreateAccountAsync(email, userInfo.name, profileImageUrl);

        return await GenerateAuthModel(account);
    }

    public async Task<AuthResponse> LoginWithTwitterAsync(string accessToken, string accessTokenSecret)
    {
        try
        {
            var consumerKey = config["Authentication:Twitter:ConsumerKey"];
            var consumerSecret = config["Authentication:Twitter:ConsumerSecret"];

            var appCredentials = new TwitterCredentials(consumerKey, consumerSecret, accessToken, accessTokenSecret);
            var userClient = new Tweetinvi.TwitterClient(appCredentials);

            var twitterUser = await userClient.Users.GetAuthenticatedUserAsync();

            if (twitterUser == null)
                throw new Exception("Unable to authenticate user with the provided Twitter Access Token");


            var email = twitterUser.Email;
            var profileImageUrl = twitterUser.ProfileImageUrl;

            if (string.IsNullOrEmpty(email))
                throw new Exception("Twitter account does not provide an email address.");


            var account = await FindOrCreateAccountAsync(email, twitterUser.Name, profileImageUrl);

            return await GenerateAuthModel(account);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in LoginWithTwitterAsync: {ex.Message}");
            throw new Exception("An error occurred during the Twitter login process. Please try again later");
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

    public async Task<List<Volunteer>> GetAllVolunteersAsync()
    {
        var volunteers = await volunteerManager.Users.ToListAsync();
        return volunteers;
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
        await emailService.SendOtpEmailAsync(email, otp);

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest model)
    {
        if (!await otpService.VerifyOtpAsync(model.Email, model.Otp))
            return Result.Failure(AuthErrors.InvalidOtp);

        var user = await accountManager.FindByEmailAsync(model.Email);
        if (user == null)
            return Result.Failure(AuthErrors.InvalidOtp);

        var resetToken = await accountManager.GeneratePasswordResetTokenAsync(user);
        var result = await accountManager.ResetPasswordAsync(user, resetToken, model.NewPassword);

        return result.Succeeded ? Result.Success() : Result.Failure(AuthErrors.InvalidOtp);
    }

    public async Task<Result> VerifyOtpAsync(string email, string otp)
        => await otpService.VerifyOtpAsync(email, otp)
            ? Result.Success()
            : Result.Failure(AuthErrors.InvalidOtp);

    public async Task<bool> DeleteAccount(string email)
    {
        var user = await accountManager.FindByEmailAsync(email);
        if (user == null) return false;

        // Delete all related data based on user type
        if (user is Volunteer volunteer)
        {
            // Delete volunteer's relationships and data
            await DeleteVolunteerRelatedData(volunteer.Id);
        }
        else if (user is Charity charity)
        {
            // Delete charity's relationships and data
            await DeleteCharityRelatedData(charity.Id);
        }

        await accountManager.DeleteAsync(user);
        return true;
    }

    private async Task DeleteVolunteerRelatedData(string volunteerId)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            // Delete volunteer's notifications
            var notifications = dbContext.Notifications
                .Where(n => n.ReceiverId == volunteerId);
            dbContext.Notifications.RemoveRange(notifications);
            

            // Delete volunteer's daily tasks
            var volunteerDailyTasks = dbContext.VolunteerDailyTasks
                .Where(vdt => vdt.VolunteerId == volunteerId);
            dbContext.VolunteerDailyTasks.RemoveRange(volunteerDailyTasks);

            // Delete volunteer's rewards
            var volunteerRewards = dbContext.Set<VolunteerReward>()
                .Where(vr => vr.VolunteerId == volunteerId);
            dbContext.Set<VolunteerReward>()
                .RemoveRange(volunteerRewards); // Delete volunteer's posts, comments, likes and reports
            
            // Delete volunteer from charities
            var volunteerInCharities = dbContext.VolunteerInCharities
                .Where(vic => vic.VolunteerId == volunteerId);
            dbContext.VolunteerInCharities.RemoveRange(volunteerInCharities);

            // Delete volunteer's applications for opportunities
            var volunteersInOpportunities = dbContext.VolunteersInOpportunities
                .Where(vio => vio.VolunteerId == volunteerId);
            dbContext.VolunteersInOpportunities.RemoveRange(volunteersInOpportunities); // Delete attendance records
            var attendances = dbContext.Attendances
                .Where(a => a.VolunteerId == volunteerId);
            dbContext.Attendances.RemoveRange(attendances);

            // Save changes before committing transaction
            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task DeleteCharityRelatedData(string charityId)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {


            // Delete notifications sent by this charity
            var notifications = dbContext.Notifications
                .Where(n => n.SenderId == charityId);
            dbContext.Notifications.RemoveRange(notifications);

            // Get all opportunities offered by this charity
            var opportunities = dbContext.Opportunities
                .Where(o => o.CharityId == charityId).ToList();

            foreach (var opportunity in opportunities)
            {
                // Delete volunteer applications for this opportunity
                var volunteersInOpportunities = dbContext.VolunteersInOpportunities
                    .Where(vio => vio.OpportunityId == opportunity.Id);
                dbContext.VolunteersInOpportunities.RemoveRange(volunteersInOpportunities);
            }

            // Delete all opportunities offered by this charity
            dbContext.Opportunities.RemoveRange(opportunities);

            // Delete volunteers associated with this charity
            var volunteerInCharities = dbContext.VolunteerInCharities
                .Where(vic => vic.CharityId == charityId);
            dbContext.VolunteerInCharities.RemoveRange(volunteerInCharities);

            // Delete attendance records associated with this charity
            var attendances = dbContext.Attendances
                .Where(a => a.CharityId == charityId);
            dbContext.Attendances.RemoveRange(attendances);

            // Save changes before committing transaction
            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(string token)
    {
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

    public async Task<bool> RevokeTokenAsync(string token)
    {
        var user = await accountManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null)
            return false;

        var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

        if (!refreshToken.IsActive)
            return false;

        refreshToken.RevokedOn = DateTime.UtcNow;

        await accountManager.UpdateAsync(user);

        return true;
    }

    private async Task<JwtSecurityToken> CreateJwtToken(Account account)
    {
        var userClaims = await accountManager.GetClaimsAsync(account);
        var role = await accountManager.GetRolesAsync(account);
        var roleClaims = role.Select(role => new Claim("role", role));

        var claims = new[]
            {
                new Claim("uid", account.Id),
                new Claim("FullName", account.FullName),
                new Claim("UserName", account.UserName),
                new Claim("Email", account.Email),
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

    private async Task<AuthResponse> GenerateAuthModel(Account account)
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

    private async Task<Account> FindOrCreateAccountAsync(string email, string fullName, string profileImageUrl = null)
    {
        var account = await volunteerManager.FindByEmailAsync(email);
        if (account != null) return account;
        account = new Volunteer()
        {
            FullName = fullName,
            UserName = email.Split('@')[0],
            Email = email,
            PictureUrl = profileImageUrl,
            HasAcceptedTerms = true
        };
        await volunteerManager.CreateAsync(account);
        await volunteerManager.AddToRoleAsync(account, Roles.Volunteer);

        return account;
    }
}