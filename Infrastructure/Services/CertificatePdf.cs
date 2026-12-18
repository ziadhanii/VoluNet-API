using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infrastructure.Services;

public static class CertificatePdf
{
    public static byte[] Render(HoursCertificate certificate, string baseUrl)
    {
        var verifyUrl = $"{baseUrl.TrimEnd('/')}/{certificate.Code}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrData = qrGenerator.CreateQrCode(verifyUrl, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrData);
        var qrBytes = qrCode.GetGraphic(20);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(60);
                page.DefaultTextStyle(style => style.FontSize(14).FontColor(Colors.Black));

                page.Content().Column(column =>
                {
                    column.Item().AlignCenter().Text("Certificate of Volunteering").FontSize(22).Bold();
                    column.Item().PaddingTop(30).AlignCenter().Text(certificate.VolunteerName);
                    column.Item().AlignCenter()
                        .Text($"has completed {certificate.TotalHours} verified volunteering hours through Taw3ny.");
                    column.Item().PaddingTop(20).AlignCenter()
                        .Text($"Issued: {certificate.IssuedAt:yyyy-MM-dd}");

                    column.Item().PaddingTop(40).AlignCenter().Width(220).Image(qrBytes);

                    column.Item().PaddingTop(30).AlignCenter()
                        .Text($"Verification code: {certificate.Code}");
                    column.Item().AlignCenter().Text($"Verify at {verifyUrl}").FontSize(11)
                        .FontColor(Colors.Grey.Darken2);
                });
            });
        }).GeneratePdf();
    }
}
