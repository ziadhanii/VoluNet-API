namespace Core.Contracts.Requests.Attendance;

public record QrCodeScanRequest(string QRCodeData, string? Notes = null);
