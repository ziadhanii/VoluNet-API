namespace Core.Errors;

public static class EmailErrors
{
    public static readonly Error SendFailed = new("Email.SendFailed",
        "We couldn't send the email right now. Please try again later.", 502);
    public static readonly Error SameEmail = new("Account.SameEmail",
        "That is already your email address.", 400);
    public static readonly Error EmailTaken = new("Account.EmailTaken",
        "That email address is already in use.", 409);
    public static readonly Error WrongPassword = new("Account.WrongPassword",
        "That password is not correct.", 400);
    public static readonly Error EmailChangeFailed = new("Account.EmailChangeFailed",
        "The email address could not be changed.", 400);
}
