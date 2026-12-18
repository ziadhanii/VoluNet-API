using QRCoder;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

using QRCoder;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
namespace Infrastructure.Services;

public class QrCodeService(Taw3nyContext context) : IQRCodeService
{
    public async Task<Result<byte[]>> GenerateQRCodeAsync(string charityId)
    {
        var charity = await context.Charities.FindAsync(charityId);
        if (charity == null)
            return Result.Failure<byte[]>(QrCodeErrors.CharityNotFound);

        var qrCodeData = $"{charityId}|{DateTime.UtcNow.Ticks}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeDataObj = qrGenerator.CreateQrCode(qrCodeData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new BitmapByteQRCode(qrCodeDataObj);
        var qrCodeImage = qrCode.GetGraphic(20);

        return Result.Success(qrCodeImage);
    }
    public async Task<Result<byte[]>> GenerateQRCodePdfAsync(string charityId)
    {
        var charity = await context.Charities.FindAsync(charityId);
        if (charity == null)
            return Result.Failure<byte[]>(QrCodeErrors.CharityNotFound);

        
        var qrCodeData = $"{charityId}|{DateTime.UtcNow.Ticks}";
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeDataObj = qrGenerator.CreateQrCode(qrCodeData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new BitmapByteQRCode(qrCodeDataObj);
        var qrCodeImage = qrCode.GetGraphic(20);

        
        using var memoryStream = new MemoryStream();
        var document = new Document(PageSize.A4, 50, 50, 50, 50);
        var writer = PdfWriter.GetInstance(document, memoryStream);
        document.Open();

        
        var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
        var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA, 14, BaseColor.DARK_GRAY);

        document.Add(new Paragraph("Taw3ny Attendance QR Code", titleFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(new Paragraph($"Charity: {charity.User.FullName}", subTitleFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(new Paragraph($"Generated on: {DateTime.Now:g}", subTitleFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(Chunk.NEWLINE);
        document.Add(Chunk.NEWLINE);

        
        var imageStream = new MemoryStream(qrCodeImage);
        var image = Image.GetInstance(imageStream);

        
        image.ScaleToFit(300f, 300f);
        image.Alignment = Element.ALIGN_CENTER;
        document.Add(image);

        
        document.Add(Chunk.NEWLINE);
        document.Add(Chunk.NEWLINE);
        var instructionFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK);
        document.Add(new Paragraph("Instructions:", instructionFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(new Paragraph("1. Display this QR code for volunteers to scan when they arrive.", instructionFont) { Alignment = Element.ALIGN_LEFT });
        document.Add(new Paragraph("2. Volunteers can use the Taw3ny mobile app to scan this code.", instructionFont) { Alignment = Element.ALIGN_LEFT });
        document.Add(new Paragraph("3. QR code is valid for 5 minutes after scanning.", instructionFont) { Alignment = Element.ALIGN_LEFT });
        document.Add(new Paragraph("4. Generate a new QR code if this one expires.", instructionFont) { Alignment = Element.ALIGN_LEFT });

        document.Close();
        return Result.Success(memoryStream.ToArray());
    }

    public async Task<bool> ValidateQRCodeAsync(string qrCodeData, string volunteerId)
    {
        try
        {
            var parts = qrCodeData.Split('|');
            if (parts.Length != 2)
                return false;

            var charityId = parts[0];
            var timestamp = long.Parse(parts[1]);
            var qrCodeTime = new DateTime(timestamp, DateTimeKind.Utc);

            
            if (DateTime.UtcNow.Subtract(qrCodeTime).TotalMinutes > 5)
                return false;

            
            var charity = await context.Charities.FindAsync(charityId);
            if (charity == null)
                return false;

            
            var volunteer = await context.Volunteers.FindAsync(volunteerId);
            return volunteer != null;
        }
        catch
        {
            return false;
        }
    }

}