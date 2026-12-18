namespace Core.DTOs.Admin;

public record AuditEntryResponse(
    long Id,
    string EntityName,
    string EntityKey,
    string Action,
    string? UserId,
    DateTime Timestamp);
