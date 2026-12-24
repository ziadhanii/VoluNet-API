using System.Text;
using Core.Contracts.Requests.Attendance;

namespace Infrastructure.Services;

public class AttendanceRecordService(IUnitOfWork unitOfWork, IMapper mapper) : IAttendanceRecordService
{
    public async Task<Result<byte[]>> ExportOpportunityReportAsync(int opportunityId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<byte[]>(AuthErrors.Unauthorized);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);

        if (opportunity is null)
            return Result.Failure<byte[]>(OpportunityErrors.NotFound);

        if (opportunity.CharityId != charityId)
            return Result.Failure<byte[]>(AttendanceErrors.NotYourEvent);

        var records = await unitOfWork.Repository<Attendance>()
            .GetAllWithSpecAsync(new AttendancesForOpportunitySpecification(opportunityId));

        var builder = new StringBuilder();
        builder.AppendLine("Volunteer,Email,Checked in,Checked out,Status,Confirmed hours,Confirmed at");

        foreach (var record in records)
        {
            builder.AppendLine(string.Join(',',
                Escape(record.Volunteer.User.FullName),
                Escape(record.Volunteer.User.Email),
                record.CheckInTime.ToString("yyyy-MM-dd HH:mm"),
                record.CheckOutTime?.ToString("yyyy-MM-dd HH:mm") ?? string.Empty,
                record.VerificationStatus.ToString(),
                record.ConfirmedHours?.ToString("0.##") ?? string.Empty,
                record.ConfirmedAt?.ToString("yyyy-MM-dd HH:mm") ?? string.Empty));
        }

        return Result.Success(Encoding.UTF8.GetBytes(builder.ToString()));
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value.Contains(',') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }

    public async Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<VolunteerAttendanceRecordResponse>(AuthErrors.Unauthorized);

        var attendances = await unitOfWork.Repository<Attendance>()
            .GetAllWithSpecAsync(new VolunteerAttendancesForRecordSpecification(volunteerId));

        var confirmed = attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed);
        var rejected = attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Rejected);
        var pending = attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Pending);
        var totalHours = attendances.Sum(a => a.ConfirmedHours ?? 0);

        var rate = attendances.Count == 0 ? 0 : Math.Round((double)confirmed / attendances.Count * 100, 1);

        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(volunteerId));

        return Result.Success(new VolunteerAttendanceRecordResponse(
            volunteerId, attendances.Count, confirmed, rejected, pending, totalHours, rate,
            volunteer?.IdentityVerifiedAt is not null, volunteer?.IdentityVerifiedAt));
    }

    public async Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordForCharityAsync(
        string volunteerId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<VolunteerAttendanceRecordResponse>(AuthErrors.Unauthorized);

        
        
        var isConnected = await unitOfWork.Repository<VolunteerInOpportunity>()
                              .GetCountWithSpecAsync(
                                  new VolunteerInOpportunityByCharitySpecification(volunteerId, charityId)) > 0
                          || await unitOfWork.Repository<VolunteerInCharity>()
                              .GetCountWithSpecAsync(
                                  new MembershipByVolunteerAndCharitySpecification(volunteerId, charityId)) > 0
                          || await unitOfWork.Repository<Attendance>()
                              .GetCountWithSpecAsync(new CriteriaSpecification<Attendance>(attendance =>
                                  attendance.VolunteerId == volunteerId
                                  && attendance.CharityId == charityId)) > 0;

        if (!isConnected)
            return Result.Failure<VolunteerAttendanceRecordResponse>(AttendanceErrors.NotYourEvent);

        return await GetVolunteerRecordAsync(volunteerId);
    }

    public async Task<Result<PagedResponse<AttendanceResponse>>> GetAttendanceAsync(AttendanceFilterRequest request,
        string? userId, bool isVolunteer)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<PagedResponse<AttendanceResponse>>(AuthErrors.Unauthorized);

        var page = isVolunteer
            ? await GetVolunteerAttendanceAsync(userId, request.StartDate, request.EndDate, request.Page,
                request.PageSize)
            : await GetCharityAttendanceAsync(userId, request.StartDate, request.EndDate, request.Page,
                request.PageSize);

        return Result.Success(new PagedResponse<AttendanceResponse>(page.Attendances, page.TotalCount));
    }

    private async Task<AttendancePage> GetVolunteerAttendanceAsync(string volunteerId, DateTime? startDate = null,
        DateTime? endDate = null, int page = 1, int pageSize = 10)
        => await GetPagedAttendanceAsync(new AttendancesByVolunteerSpecification(volunteerId, startDate, endDate),
            page, pageSize);

    private async Task<AttendancePage> GetCharityAttendanceAsync(string charityId, DateTime? startDate = null,
        DateTime? endDate = null, int page = 1, int pageSize = 10)
        => await GetPagedAttendanceAsync(new AttendancesByCharityListingSpecification(charityId, startDate, endDate),
            page, pageSize);

    private async Task<AttendancePage> GetPagedAttendanceAsync(BaseSpecifications<Attendance> specification,
        int page, int pageSize)
    {
        var totalCount = await unitOfWork.Repository<Attendance>().GetCountWithSpecAsync(specification);

        specification.ApplyPagination((page - 1) * pageSize, pageSize);

        var attendances = await unitOfWork.Repository<Attendance>().GetAllWithSpecAsync(specification);

        return new AttendancePage(attendances.Select(attendance => mapper.Map<AttendanceResponse>(attendance))
            .ToList(), totalCount);
    }

    private sealed record AttendancePage(IReadOnlyList<AttendanceResponse> Attendances, int TotalCount);
}
