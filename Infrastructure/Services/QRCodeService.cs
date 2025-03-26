using Core.Interfaces;
using Infrastructure.Data;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace Infrastructure.Services;

public class QRCodeService : IQRCodeService
{
    private readonly VoluNetContext _context;
    private readonly IConfiguration _configuration;

    public QRCodeService(VoluNetContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<byte[]> GenerateQRCodeAsync(string charityId)
    {
        var charity = await _context.Charities.FindAsync(charityId);
        if (charity == null)
            throw new ArgumentException("Charity not found");

        // Create QR code data with charity ID and timestamp for security
        var qrCodeData = $"{charityId}|{DateTime.UtcNow.Ticks}";
        
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeDataObj = qrGenerator.CreateQrCode(qrCodeData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new BitmapByteQRCode(qrCodeDataObj);
        var qrCodeImage = qrCode.GetGraphic(20);
        
        return qrCodeImage;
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

            // Check if QR code is not expired (e.g., 5 minutes)
            if (DateTime.UtcNow.Subtract(qrCodeTime).TotalMinutes > 5)
                return false;

            // Check if charity exists
            var charity = await _context.Charities.FindAsync(charityId);
            if (charity == null)
                return false;

            // Check if volunteer exists
            var volunteer = await _context.Volunteers.FindAsync(volunteerId);
            if (volunteer == null)
                return false;

            return true;
        }
        catch
        {
            return false;
        }
    }
}