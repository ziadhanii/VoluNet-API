namespace Infrastructure.Specifications;

public class CertificatesByVolunteerSpecification : BaseSpecifications<HoursCertificate>
{
    public CertificatesByVolunteerSpecification(string volunteerId)
        : base(certificate => certificate.VolunteerId == volunteerId)
        => AddOrderByDescending(certificate => certificate.IssuedAt);
}
