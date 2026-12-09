namespace Core.Interfaces;

public interface IQRCodeService
{
    Task<byte[]> GenerateQRCodeAsync(string charityId);
    Task<byte[]> GenerateQRCodePdfAsync(string charityId);
    Task<bool> ValidateQRCodeAsync(string qrCodeData, string volunteerId);
}