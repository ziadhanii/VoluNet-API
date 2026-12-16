namespace API.DTOs.Attendance;

public record QrCodeScanRequest(string QRCodeData, string? Notes = null);
