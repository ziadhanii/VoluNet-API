namespace Core.Interfaces;

public interface IAttendanceQrService
{
    string CreatePayload(int opportunityId);

    bool TryReadPayload(string payload, out int opportunityId);
}
