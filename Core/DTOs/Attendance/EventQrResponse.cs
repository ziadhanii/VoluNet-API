namespace Core.DTOs.Attendance;

/// <summary>
/// A code the volunteer scans. It carries the opportunity and the window it is
/// valid for, and the client should ask for a fresh one rather than keep this.
/// </summary>
public record EventQrResponse(int OpportunityId, string Payload, int ValidForSeconds);
