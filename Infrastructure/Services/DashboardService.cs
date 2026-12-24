using Core.Contracts.Requests.Dashboard;
using Core.Enums;

namespace Infrastructure.Services;

public class DashboardService(Taw3nyContext context) : IDashboardService
{
    public async Task<Result<CharityDashboardResponse>> GetCharityDashboardAsync(string? charityId,
        DashboardFilterRequest filter)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<CharityDashboardResponse>(AuthErrors.Unauthorized);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var from = DateTime.UtcNow.AddDays(-filter.Days);

        var opportunities = context.Opportunities.Where(o => o.CharityId == charityId);

        var totalOpportunities = await opportunities.CountAsync();
        var openOpportunities = await opportunities.CountAsync(o => o.EndDate >= today);

        var applications = context.VolunteersInOpportunities
            .Where(a => a.Opportunity.CharityId == charityId && a.ApplicationDate >= from);

        var pending = await applications.CountAsync(a => a.Status == VolunteerOpportunityStatus.Pending);
        var approved = await applications.CountAsync(a => a.Status == VolunteerOpportunityStatus.Approved);
        var rejected = await applications.CountAsync(a => a.Status == VolunteerOpportunityStatus.Rejected);

        var attendance = context.Attendances.Where(a => a.CharityId == charityId && a.CheckInTime >= from);

        var pendingAttendances = await attendance
            .CountAsync(a => a.VerificationStatus == AttendanceVerificationStatus.Pending);

        var confirmedHours = await attendance
            .Where(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed)
            .SumAsync(a => a.ConfirmedHours ?? 0);

        var topVolunteers = await attendance
            .Where(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed)
            .GroupBy(a => new { a.VolunteerId, a.Volunteer.User.FullName })
            .Select(g => new TopVolunteerResponse(g.Key.VolunteerId, g.Key.FullName,
                g.Sum(a => a.ConfirmedHours ?? 0), g.Count()))
            .OrderByDescending(v => v.Hours)
            .Take(5)
            .ToListAsync();

        var topOpportunities = await opportunities
            .OrderByDescending(o => o.VolunteerOpportunities.Count)
            .Take(5)
            .Select(o => new TopOpportunityResponse(o.Id, o.Title, o.StartDate,
                o.VolunteerOpportunities.Count))
            .ToListAsync();

        return Result.Success(new CharityDashboardResponse(totalOpportunities, openOpportunities, pending,
            approved, rejected, pendingAttendances, confirmedHours, topVolunteers, topOpportunities));
    }

    public async Task<Result<VolunteerDashboardResponse>> GetVolunteerDashboardAsync(string? volunteerId,
        DashboardFilterRequest filter)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<VolunteerDashboardResponse>(AuthErrors.Unauthorized);

        var from = DateTime.UtcNow.AddDays(-filter.Days);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var applications = context.VolunteersInOpportunities.Where(a => a.VolunteerId == volunteerId);

        var total = await applications.CountAsync();
        var pending = await applications.CountAsync(a => a.Status == VolunteerOpportunityStatus.Pending);
        var approved = await applications.CountAsync(a => a.Status == VolunteerOpportunityStatus.Approved);

        var attendance = context.Attendances
            .Where(a => a.VolunteerId == volunteerId && a.OpportunityId != null && a.CheckInTime >= from);

        var scanned = await attendance.CountAsync();
        var confirmedEvents = await attendance
            .CountAsync(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed);
        var hours = await attendance
            .Where(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed)
            .SumAsync(a => a.ConfirmedHours ?? 0);

        var points = await context.Volunteers
            .Where(v => v.Id == volunteerId)
            .Select(v => v.TotalPoints)
            .FirstOrDefaultAsync();

        var upcoming = await context.Opportunities
            .Where(o => o.StartDate >= today
                        && o.VolunteerOpportunities.All(a => a.VolunteerId != volunteerId))
            .OrderBy(o => o.StartDate)
            .Take(5)
            .Select(o => new TopOpportunityResponse(o.Id, o.Title, o.StartDate,
                o.VolunteerOpportunities.Count))
            .ToListAsync();

        var rate = scanned == 0 ? 0 : Math.Round((double)confirmedEvents / scanned * 100, 1);

        return Result.Success(new VolunteerDashboardResponse(total, pending, approved, confirmedEvents, hours,
            rate, points, upcoming));
    }

    public async Task<Result<AdminDashboardResponse>> GetAdminDashboardAsync(DashboardFilterRequest filter)
    {
        var from = DateTime.UtcNow.AddDays(-filter.Days);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var charities = await context.Charities.CountAsync();
        var verified = await context.Charities
            .CountAsync(c => c.VerificationStatus == CharityVerificationStatus.Approved);
        var volunteers = await context.Volunteers.CountAsync();
        var liveOpportunities = await context.Opportunities.CountAsync(o => o.EndDate >= today);

        var applications = await context.VolunteersInOpportunities
            .CountAsync(a => a.ApplicationDate >= from);

        var attendance = context.Attendances.Where(a => a.CheckInTime >= from);
        var confirmedAttendances = await attendance
            .CountAsync(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed);
        var hours = await attendance
            .Where(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed)
            .SumAsync(a => a.ConfirmedHours ?? 0);

        var topCharities = await context.Charities
            .Select(c => new TopCharityResponse(c.Id, c.User.FullName,
                c.VolunteerOpportunities.Count, c.VolunteerCharities.Count))
            .OrderByDescending(c => c.Opportunities)
            .Take(5)
            .ToListAsync();

        return Result.Success(new AdminDashboardResponse(charities, verified, volunteers, liveOpportunities,
            applications, confirmedAttendances, hours, topCharities));
    }
}
