namespace Core.Interfaces;

/// <summary>
/// Builds and checks the rotating code a volunteer scans at an event. The code is
/// only valid for the current window and the one before it, so a screenshot shared
/// later does not work.
/// </summary>
public interface IAttendanceQrService
{
    string CreatePayload(int opportunityId);

    bool TryReadPayload(string payload, out int opportunityId);
}
