using System.Security.Cryptography;

namespace Infrastructure.Services;

public class CertificateService(IUnitOfWork unitOfWork) : ICertificateService
{
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task<Result<HoursCertificateResponse>> IssueAsync(string? volunteerId, string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure<HoursCertificateResponse>(AuthErrors.Unauthorized);

        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerWithUserByIdSpecification(volunteerId));
        if (volunteer is null)
            return Result.Failure<HoursCertificateResponse>(IdentityErrors.VolunteerNotFound);

        var totalHours = await ConfirmedHoursAsync(volunteerId);
        if (totalHours <= 0)
            return Result.Failure<HoursCertificateResponse>(CertificateErrors.NoConfirmedHours);

        var existing = await unitOfWork.Repository<HoursCertificate>()
            .GetFirstWithSpecAsync(
                new LatestCertificateForVolunteerSpecification(volunteerId, totalHours));

        var certificate = existing ?? new HoursCertificate
        {
            Code = await UniqueCodeAsync(),
            VolunteerId = volunteerId,
            VolunteerName = volunteer.User.FullName,
            TotalHours = totalHours,
            IssuedAt = DateTime.UtcNow
        };

        if (existing is null)
        {
            await unitOfWork.Repository<HoursCertificate>().AddAsync(certificate);
            await unitOfWork.CompleteAsync();
        }

        return Result.Success(ToResponse(certificate, baseUrl));
    }

    public async Task<Result<CertificateVerificationResponse>> VerifyAsync(string code)
    {
        var certificate = await unitOfWork.Repository<HoursCertificate>()
            .GetFirstWithSpecAsync(new CertificateByCodeSpecification(Normalize(code)));

        if (certificate is null)
            return Result.Failure<CertificateVerificationResponse>(CertificateErrors.NotFound);

        return Result.Success(new CertificateVerificationResponse(
            certificate.Code,
            certificate.VolunteerName,
            certificate.TotalHours,
            certificate.IssuedAt,
            certificate.RevokedAt is null));
    }

    public async Task<Result<byte[]>> GeneratePdfAsync(string code, string baseUrl)
    {
        var certificate = await unitOfWork.Repository<HoursCertificate>()
            .GetFirstWithSpecAsync(new CertificateByCodeSpecification(Normalize(code)));

        if (certificate is null)
            return Result.Failure<byte[]>(CertificateErrors.NotFound);

        if (certificate.RevokedAt is not null)
            return Result.Failure<byte[]>(CertificateErrors.Revoked);

        return Result.Success(CertificatePdf.Render(certificate, baseUrl));
    }

    private async Task<int> ConfirmedHoursAsync(string volunteerId)
    {
        var hours = await unitOfWork.Repository<Attendance>()
            .SumAsync(new ConfirmedAttendancesByVolunteerSpecification(volunteerId),
                attendance => attendance.ConfirmedHours ?? 0);

        return (int)hours;
    }

    private async Task<string> UniqueCodeAsync()
    {
        while (true)
        {
            var code = RandomNumberGenerator.GetString(CodeAlphabet, 10);
            var existing = await unitOfWork.Repository<HoursCertificate>()
                .GetCountWithSpecAsync(new CriteriaSpecification<HoursCertificate>(certificate =>
                    certificate.Code == code));

            if (existing == 0)
                return code;
        }
    }

    private static HoursCertificateResponse ToResponse(HoursCertificate certificate, string baseUrl)
    {
        var root = baseUrl.TrimEnd('/');
        var verificationPath = $"/{certificate.Code}";

        return new HoursCertificateResponse(
            certificate.Code,
            certificate.VolunteerName,
            certificate.TotalHours,
            certificate.IssuedAt,
            $"{root}{verificationPath}",
            $"{root}{verificationPath}/file");
    }

    private static string Normalize(string code) => code.Trim().ToUpperInvariant();

    public async Task<Result<List<HoursCertificateResponse>>> GetMineAsync(string? volunteerId, string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure<List<HoursCertificateResponse>>(AuthErrors.Unauthorized);

        var certificates = await unitOfWork.Repository<HoursCertificate>()
            .GetAllWithSpecAsync(new CertificatesByVolunteerSpecification(volunteerId));

        return Result.Success(certificates.Select(c => ToResponse(c, baseUrl)).ToList());
    }
}
