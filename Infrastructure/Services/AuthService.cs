using Facebook;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> accountManager,
    IEmailService emailService,
    IOTPService otpService,
    IConfiguration config,
    ILogger<AuthService> logger,
    INotificationDispatcher notificationDispatcher,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ITokenService tokenService)
    : IAuthService
{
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

        return Result.Success(await tokenService.IssueAsync(user));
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

        return Result.Success(await tokenService.IssueAsync(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest model)
    {
        var user = await accountManager.FindByEmailAsync(model.Email);
        if (user == null || !await accountManager.CheckPasswordAsync(user, model.Password))
            return Result.Failure<AuthResponse>(AuthErrors.InvalidCredentials);

        return Result.Success(await tokenService.IssueAsync(user));
    }

    public async Task<Result<AuthResponse>> LoginWithGoogleAsync(string idToken)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken);

        if (payload == null)
            return Result.Failure<AuthResponse>(AuthErrors.InvalidExternalToken);

        var account = await FindOrCreateAccountAsync(payload.Email, payload.Name, payload.Picture);
        return Result.Success(await tokenService.IssueAsync(account));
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

        return Result.Success(await tokenService.IssueAsync(account));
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

            return Result.Success(await tokenService.IssueAsync(account));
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

        return Result.Success(await tokenService.IssueAsync(user));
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