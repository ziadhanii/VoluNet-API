using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using System.IO;
namespace Infrastructure.Services;

public class QrCodeService(IUnitOfWork unitOfWork) : IQRCodeService
{
    public async Task<Result<byte[]>> GenerateQRCodeAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<byte[]>(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity == null)
            return Result.Failure<byte[]>(QrCodeErrors.CharityNotFound);

        var qrCodeData = $"{charityId}|{DateTime.UtcNow.Ticks}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeDataObj = qrGenerator.CreateQrCode(qrCodeData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new BitmapByteQRCode(qrCodeDataObj);
        var qrCodeImage = qrCode.GetGraphic(20);

        return Result.Success(qrCodeImage);
    }
    public async Task<Result<byte[]>> GenerateQRCodePdfAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<byte[]>(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity == null)
            return Result.Failure<byte[]>(QrCodeErrors.CharityNotFound);

        var qrCodeData = $"{charityId}|{DateTime.UtcNow.Ticks}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeDataObj = qrGenerator.CreateQrCode(qrCodeData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeDataObj);
        var qrCodeImage = qrCode.GetGraphic(20);

        return Result.Success(Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(50);
                page.DefaultTextStyle(style => style.FontSize(14).FontColor(Colors.Black));

                page.Content().Column(column =>
                {
                    column.Item().AlignCenter().Text("Taw3ny Attendance QR Code").FontSize(18).Bold();
                    column.Item().PaddingTop(10).AlignCenter().Text($"Charity: {charity.User.FullName}");
                    column.Item().AlignCenter().Text($"Generated on: {DateTime.Now:g}");
                    column.Item().PaddingTop(40).AlignCenter().Width(300).Image(qrCodeImage);
                    column.Item().PaddingTop(40).AlignCenter()
                        .Text("Volunteers scan this code to check in and out.");
                });
            });
        }).GeneratePdf());
    }

    public async Task<bool> ValidateQRCodeAsync(string? qrCodeData, string? volunteerId)
    {
        if (string.IsNullOrEmpty(qrCodeData) || string.IsNullOrEmpty(volunteerId))
            return false;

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

            
            var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
            if (charity == null)
                return false;

            
            var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
            return volunteer != null;
        }
        catch
        {
            return false;
        }
    }

}
