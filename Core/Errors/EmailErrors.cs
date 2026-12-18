namespace Core.Errors;

public static class EmailErrors
{
    public static readonly Error SendFailed = new("Email.SendFailed",
        "We couldn't send the email right now. Please try again later.", 502);
}
