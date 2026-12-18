namespace Core.Errors;

public static class CertificateErrors
{
    public static readonly Error NoConfirmedHours = new("Certificate.NoConfirmedHours",
        "There are no confirmed hours to certify yet.", 400);
    public static readonly Error NotFound = new("Certificate.NotFound",
        "We couldn't find a certificate with that code.", 404);
    public static readonly Error Revoked = new("Certificate.Revoked",
        "That certificate has been withdrawn.", 410);
}
