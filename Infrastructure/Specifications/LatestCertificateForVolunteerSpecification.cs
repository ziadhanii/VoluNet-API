namespace Infrastructure.Specifications;

public class LatestCertificateForVolunteerSpecification : BaseSpecifications<HoursCertificate>
{
    public LatestCertificateForVolunteerSpecification(string volunteerId, int totalHours)
        : base(certificate => certificate.VolunteerId == volunteerId
                              && certificate.RevokedAt == null
                              && certificate.TotalHours == totalHours)
        => AddOrderByDescending(certificate => certificate.IssuedAt);
}
