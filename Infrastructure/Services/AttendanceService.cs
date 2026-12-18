using Core.Common;
using Core.Errors;
using Core.DTOs.Attendance;
using Infrastructure.Data;
using MapsterMapper;

namespace Infrastructure.Services;

public class AttendanceService(Taw3nyContext context, IUnitOfWork unitOfWork, IMapper mapper)
    : IAttendanceService
{
    public async Task<Result<AttendanceDto>> CheckInAsync(string volunteerId, string charityId, string? notes = null)
    {
        var volunteer = await context.Volunteers.FindAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<AttendanceDto>(VolunteerErrors.NotFound);

        var charity = await context.Charities.FindAsync(charityId);
        if (charity is null)
            return Result.Failure<AttendanceDto>(CharityErrors.NotFound);

        var currentAttendance = await GetCurrentAttendanceAsync(volunteerId, charityId);
        if (currentAttendance is not null)
            return Result.Failure<AttendanceDto>(AttendanceErrors.AlreadyCheckedIn);

        var attendance = new Attendance
        {
            VolunteerId = volunteerId,
            CharityId = charityId,
            CheckInTime = DateTime.UtcNow,
            Notes = notes
        };

        context.Attendances.Add(attendance);
        await unitOfWork.CompleteAsync();

        attendance.Volunteer = volunteer;
        attendance.Charity = charity;

        return Result.Success(mapper.Map<AttendanceDto>(attendance));
    }

    public async Task<Result<AttendanceDto>> CheckOutAsync(string volunteerId, string charityId, string? notes = null)
    {
        var currentAttendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a =>
                a.VolunteerId == volunteerId &&
                a.CharityId == charityId &&
                a.CheckOutTime == null);

        if (currentAttendance is null)
            return Result.Failure<AttendanceDto>(AttendanceErrors.NoActiveCheckIn);

        if (currentAttendance.CheckInTime > DateTime.UtcNow)
            return Result.Failure<AttendanceDto>(AttendanceErrors.InvalidCheckInTime);

        currentAttendance.CheckOutTime = DateTime.UtcNow;
        currentAttendance.Notes = notes;
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceDto>(currentAttendance));
    }

    public async Task<Result<(IEnumerable<AttendanceDto> Attendances, int TotalCount)>> GetVolunteerAttendanceAsync(
        string volunteerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10)
    {
        var query = context.Attendances
            .Include(a => a.Charity)
            .Include(a => a.Volunteer)
            .Where(a => a.VolunteerId == volunteerId);

        return Result.Success(await GetPagedAttendanceAsync(query, startDate, endDate, page, pageSize));
    }

    public async Task<Result<(IEnumerable<AttendanceDto> Attendances, int TotalCount)>> GetCharityAttendanceAsync(
        string charityId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10)
    {
        var query = context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .Where(a => a.CharityId == charityId);

        return Result.Success(await GetPagedAttendanceAsync(query, startDate, endDate, page, pageSize));
    }

    public async Task<AttendanceDto?> GetCurrentAttendanceAsync(string volunteerId, string charityId)
    {
        var attendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a =>
                a.VolunteerId == volunteerId &&
                a.CharityId == charityId &&
                a.CheckOutTime == null);

        return attendance is not null ? mapper.Map<AttendanceDto>(attendance) : null;
    }

    private async Task<(IEnumerable<AttendanceDto> Attendances, int TotalCount)> GetPagedAttendanceAsync(
        IQueryable<Attendance> query,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        if (startDate.HasValue)
            query = query.Where(a => a.CheckInTime >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(a => a.CheckInTime <= endDate.Value);

        var totalCount = await query.CountAsync();

        var attendances = await query
            .OrderByDescending(a => a.CheckInTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (attendances.Select(attendance => mapper.Map<AttendanceDto>(attendance)), totalCount);
    }

}
