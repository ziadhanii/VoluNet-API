namespace Core.DTOs.Attendance;

public record EventQrResponse(int OpportunityId, string Payload, int ValidForSeconds);
