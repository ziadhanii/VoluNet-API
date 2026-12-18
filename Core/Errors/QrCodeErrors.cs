namespace Core.Errors;

public static class QrCodeErrors
{
    public static readonly Error CharityNotFound = new("QrCode.CharityNotFound",
        "We couldn't find that charity.", 404);
    public static readonly Error GenerationFailed = new("QrCode.GenerationFailed",
        "We couldn't generate the QR code right now. Please try again.", 500);
}
