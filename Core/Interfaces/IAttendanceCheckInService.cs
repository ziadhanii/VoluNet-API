namespace Core.Interfaces;

public interface IAttendanceCheckInService
{
    Task<Result<AttendanceResponse>> CheckInAsync(string volunteerId, string charityId, string? notes = null);
    Task<Result<AttendanceResponse>> CheckOutAsync(string volunteerId, string charityId, string? notes = null);
    Task<Result<EventQrResponse>> CreateEventQrAsync(int opportunityId, string? charityId);
    Task<Result<AttendanceResponse>> ScanEventAsync(string payload, string? volunteerId, string? notes = null);
    Task<Result<QrCodeScanResponse>> ScanCharityQrAsync(QrCodeScanRequest request, string? volunteerId);
}
