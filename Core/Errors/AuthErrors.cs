namespace Core.Errors;

public static class AuthErrors
{
    public static readonly Error Unauthorized = new("Auth.Unauthorized", "You need to log in to access this information.", 401);
    public static readonly Error InvalidToken = new("Auth.InvalidToken", "Invalid or missing token.", 401);
    public static readonly Error EmailAlreadyInUse = new("Auth.EmailAlreadyInUse", "It seems this email is already in use. Please try another one.", 400);
    public static readonly Error TermsNotAccepted = new("Auth.TermsNotAccepted", "Please accept the terms and conditions to proceed.", 400);
    public static readonly Error InvalidCredentials = new("Auth.InvalidCredentials", "Invalid credentials. Please check your email and password and try again.", 400);
    public static readonly Error PasswordChangeFailed = new("Auth.PasswordChangeFailed", "We couldn't change your password. Please check your current password and try again.", 400);
    public static readonly Error UserNotFound = new("Auth.UserNotFound", "We couldn't find a user with that email. Please check and try again.", 404);
    public static readonly Error InvalidOtp = new("Auth.InvalidOtp", "The OTP is invalid or has expired.", 400);
    public static readonly Error RegistrationFailed = new("Auth.RegistrationFailed", "We couldn't create the account. Please check the details and try again.", 400);
    public static readonly Error InvalidExternalToken = new("Auth.InvalidExternalToken", "The sign-in token is not valid. Please sign in again.", 400);
    public static readonly Error ExternalEmailMissing = new("Auth.ExternalEmailMissing", "This account does not share an email address, so we can't sign you in with it.", 400);
    public static readonly Error ExternalLoginFailed = new("Auth.ExternalLoginFailed", "The external sign-in did not complete. Please try again.", 400);
}
