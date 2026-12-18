namespace Core.Errors;

public static class OtpErrors
{
    public static readonly Error StoreUnavailable = new("Otp.StoreUnavailable",
        "We couldn't reach the verification service right now. Please try again in a moment.", 503);
}
