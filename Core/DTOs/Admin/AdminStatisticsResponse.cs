namespace Core.DTOs.Admin;

public record AdminStatisticsResponse(
    int Charities,
    int VerifiedCharities,
    int Volunteers,
    int Opportunities,
    int PendingApplications,
    int ApprovedApplications,
    int ConfirmedAttendances,
    int PendingAttendances,
    decimal ConfirmedHours);
