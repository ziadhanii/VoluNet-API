namespace Core.Interfaces;

public interface IQRCodeService
{
    Task<Result<byte[]>> GenerateQRCodeAsync(string? charityId);
    Task<Result<byte[]>> GenerateQRCodePdfAsync(string? charityId);
    Task<bool> ValidateQRCodeAsync(string? qrCodeData, string? volunteerId);
}