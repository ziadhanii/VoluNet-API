namespace Core.Interfaces;

public interface ICertificateService
{
    Task<Result<HoursCertificateResponse>> IssueAsync(string? volunteerId, string baseUrl);
    Task<Result<CertificateVerificationResponse>> VerifyAsync(string code);
    Task<Result<byte[]>> GeneratePdfAsync(string code, string baseUrl);

    Task<Result<List<HoursCertificateResponse>>> GetMineAsync(string? volunteerId, string baseUrl);
}
