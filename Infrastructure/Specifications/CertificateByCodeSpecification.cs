namespace Infrastructure.Specifications;

public class CertificateByCodeSpecification(string code)
    : BaseSpecifications<HoursCertificate>(certificate => certificate.Code == code);
