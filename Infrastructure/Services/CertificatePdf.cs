using iTextSharp.text;
using iTextSharp.text.pdf;
using QRCoder;

namespace Infrastructure.Services;

public static class CertificatePdf
{
    public static byte[] Render(HoursCertificate certificate, string baseUrl)
    {
        var verifyUrl = $"{baseUrl.TrimEnd('/')}/api/certificates/{certificate.Code}";

        using var memoryStream = new MemoryStream();
        var document = new Document(PageSize.A4, 60, 60, 60, 60);
        var writer = PdfWriter.GetInstance(document, memoryStream);
        document.Open();

        var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 22, BaseColor.BLACK);
        var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 14, BaseColor.BLACK);
        var smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.DARK_GRAY);

        document.Add(new Paragraph("Certificate of Volunteering", titleFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(Chunk.NEWLINE);
        document.Add(new Paragraph(certificate.VolunteerName, bodyFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(new Paragraph(
            $"has completed {certificate.TotalHours} verified volunteering hours through Taw3ny.",
            bodyFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(Chunk.NEWLINE);
        document.Add(new Paragraph($"Issued: {certificate.IssuedAt:yyyy-MM-dd}", bodyFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(Chunk.NEWLINE);

        using var qrGenerator = new QRCodeGenerator();
        using var qrData = qrGenerator.CreateQrCode(verifyUrl, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new BitmapByteQRCode(qrData);
        var qrBytes = qrCode.GetGraphic(20);

        using var imageStream = new MemoryStream(qrBytes);
        var image = Image.GetInstance(imageStream);
        image.ScaleToFit(220f, 220f);
        image.Alignment = Element.ALIGN_CENTER;
        document.Add(image);

        document.Add(Chunk.NEWLINE);
        document.Add(new Paragraph($"Verification code: {certificate.Code}", bodyFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(new Paragraph($"Verify at {verifyUrl}", smallFont) { Alignment = Element.ALIGN_CENTER });

        document.Close();
        writer.Close();

        return memoryStream.ToArray();
    }
}
