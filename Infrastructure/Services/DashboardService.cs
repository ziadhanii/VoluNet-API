using Core.Contracts.Requests.Dashboard;
using Core.Enums;

namespace Infrastructure.Services;

public class DashboardService(IUnitOfWork unitOfWork) : IDashboardService
{
    public async Task<Result<CharityDashboardResponse>> GetCharityDashboardAsync(string? charityId,
        DashboardFilterRequest filter)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<CharityDashboardResponse>(AuthErrors.Unauthorized);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var from = DateTime.UtcNow.AddDays(-filter.Days);

        var totalOpportunities = await unitOfWork.Repository<Opportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Opportunity>(opportunity =>
                opportunity.CharityId == charityId));

        var openOpportunities = await unitOfWork.Repository<Opportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Opportunity>(opportunity =>
                opportunity.CharityId == charityId && opportunity.EndDate >= today));

        var pending = await CountApplicationsAsync(charityId, from, VolunteerOpportunityStatus.Pending);
        var approved = await CountApplicationsAsync(charityId, from, VolunteerOpportunityStatus.Approved);
        var rejected = await CountApplicationsAsync(charityId, from, VolunteerOpportunityStatus.Rejected);

        var pendingAttendances = await unitOfWork.Repository<Attendance>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Attendance>(attendance =>
                attendance.CharityId == charityId
                && attendance.CheckInTime >= from
                && attendance.VerificationStatus == AttendanceVerificationStatus.Pending));

        var confirmedHours = await unitOfWork.Repository<Attendance>()
            .SumAsync(new CriteriaSpecification<Attendance>(attendance =>
                    attendance.CharityId == charityId
                    && attendance.CheckInTime >= from
                    && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed),
                attendance => attendance.ConfirmedHours ?? 0);

        var topVolunteers = await unitOfWork.Repository<Attendance>()
            .GetListAsync(new TopVolunteersForCharityQuerySpecification(charityId, from));

        var topOpportunities = await unitOfWork.Repository<Opportunity>()
            .GetListAsync(new TopOpportunitiesForCharityQuerySpecification(charityId));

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

        var total = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<VolunteerInOpportunity>(application =>
                application.VolunteerId == volunteerId));

        var pending = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<VolunteerInOpportunity>(application =>
                application.VolunteerId == volunteerId
                && application.Status == VolunteerOpportunityStatus.Pending));

        var approved = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<VolunteerInOpportunity>(application =>
                application.VolunteerId == volunteerId
                && application.Status == VolunteerOpportunityStatus.Approved));

        var scanned = await unitOfWork.Repository<Attendance>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Attendance>(attendance =>
                attendance.VolunteerId == volunteerId
                && attendance.OpportunityId != null
                && attendance.CheckInTime >= from));

        var confirmedEvents = await unitOfWork.Repository<Attendance>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Attendance>(attendance =>
                attendance.VolunteerId == volunteerId
                && attendance.OpportunityId != null
                && attendance.CheckInTime >= from
                && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed));

        var hours = await unitOfWork.Repository<Attendance>()
            .SumAsync(new CriteriaSpecification<Attendance>(attendance =>
                    attendance.VolunteerId == volunteerId
                    && attendance.OpportunityId != null
                    && attendance.CheckInTime >= from
                    && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed),
                attendance => attendance.ConfirmedHours ?? 0);

        var points = await unitOfWork.Repository<Volunteer>()
            .GetSingleAsync(new VolunteerPointsQuerySpecification(volunteerId));

        var upcoming = await unitOfWork.Repository<Opportunity>()
            .GetListAsync(new UpcomingOpportunitiesForVolunteerQuerySpecification(volunteerId, today));

        var rate = scanned == 0 ? 0 : Math.Round((double)confirmedEvents / scanned * 100, 1);

        return Result.Success(new VolunteerDashboardResponse(total, pending, approved, confirmedEvents, hours,
            rate, points, upcoming));
    }

    public async Task<Result<AdminDashboardResponse>> GetAdminDashboardAsync(DashboardFilterRequest filter)
    {
        var from = DateTime.UtcNow.AddDays(-filter.Days);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var charities = await unitOfWork.Repository<Charity>().GetCountAsync();

        var verified = await unitOfWork.Repository<Charity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Charity>(charity =>
                charity.VerificationStatus == CharityVerificationStatus.Approved));

        var volunteers = await unitOfWork.Repository<Volunteer>().GetCountAsync();

        var liveOpportunities = await unitOfWork.Repository<Opportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Opportunity>(opportunity =>
                opportunity.EndDate >= today));

        var applications = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<VolunteerInOpportunity>(application =>
                application.ApplicationDate >= from));

        var confirmedAttendances = await unitOfWork.Repository<Attendance>()
            .GetCountWithSpecAsync(new CriteriaSpecification<Attendance>(attendance =>
                attendance.CheckInTime >= from
                && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed));

        var hours = await unitOfWork.Repository<Attendance>()
            .SumAsync(new CriteriaSpecification<Attendance>(attendance =>
                    attendance.CheckInTime >= from
                    && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed),
                attendance => attendance.ConfirmedHours ?? 0);

        var topCharities = await unitOfWork.Repository<Charity>()
            .GetListAsync(new TopCharitiesQuerySpecification());

        return Result.Success(new AdminDashboardResponse(charities, verified, volunteers, liveOpportunities,
            applications, confirmedAttendances, hours, topCharities));
    }

    private async Task<int> CountApplicationsAsync(string charityId, DateTime from,
        VolunteerOpportunityStatus status)
        => await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(new CriteriaSpecification<VolunteerInOpportunity>(application =>
                application.Opportunity.CharityId == charityId
                && application.ApplicationDate >= from
                && application.Status == status));
}
