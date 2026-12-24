namespace Core.Contracts.Responses.Attendance;

public record EventQrResponse(int OpportunityId, string Payload, int ValidForSeconds);
