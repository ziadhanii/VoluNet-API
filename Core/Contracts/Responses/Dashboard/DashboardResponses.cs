namespace Core.Contracts.Responses.Dashboard;

public record CharityDashboardResponse(
    int TotalOpportunities,
    int OpenOpportunities,
    int PendingApplications,
    int ApprovedApplications,
    int RejectedApplications,
    int PendingAttendances,
    decimal ConfirmedHours,
    IReadOnlyList<TopVolunteerResponse> TopVolunteers,
    IReadOnlyList<TopOpportunityResponse> TopOpportunities);

public record VolunteerDashboardResponse(
    int TotalApplications,
    int PendingApplications,
    int ApprovedApplications,
    int ConfirmedEvents,
    decimal ConfirmedHours,
    double AttendanceRate,
    int Points,
    IReadOnlyList<TopOpportunityResponse> UpcomingOpportunities);

public record AdminDashboardResponse(
    int Charities,
    int VerifiedCharities,
    int Volunteers,
    int LiveOpportunities,
    int ApplicationsInRange,
    int ConfirmedAttendances,
    decimal ConfirmedHours,
    IReadOnlyList<TopCharityResponse> TopCharities);

public record TopVolunteerResponse(string VolunteerId, string FullName, decimal Hours, int Events);

public record TopOpportunityResponse(int OpportunityId, string Title, DateOnly StartDate, int Applications);

public record TopCharityResponse(string CharityId, string FullName, int Opportunities, int Volunteers);
