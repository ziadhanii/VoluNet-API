using Core.DTOs.Attendance;

using Core.DTOs.Attendance;
namespace Infrastructure.Services;

public class AttendanceService(
    Taw3nyContext context,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAttendanceQrService qrService,
    INotificationDispatcher notificationDispatcher,
    IVolunteerHoursCalculator hoursCalculator,
    IImageService imageService)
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

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            charityId,
            "حضور متطوع",
            $"{volunteer.User?.FullName} سجّل حضوره الآن.",
            SenderId: volunteerId,
            SenderName: volunteer.User?.FullName) { Category = NotificationCategory.Attendance });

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

    public async Task<Result<EventQrResponse>> CreateEventQrAsync(int opportunityId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<EventQrResponse>(AuthErrors.Unauthorized);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure<EventQrResponse>(OpportunityErrors.NotFound);

        if (opportunity.CharityId != charityId)
            return Result.Failure<EventQrResponse>(OpportunityErrors.UnauthorizedAction);

        return Result.Success(new EventQrResponse(opportunityId, qrService.CreatePayload(opportunityId), 60));
    }

    public async Task<Result<AttendanceDto>> ScanEventAsync(string payload, string? volunteerId, string? notes = null)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<AttendanceDto>(AuthErrors.Unauthorized);

        if (!qrService.TryReadPayload(payload, out var opportunityId))
            return Result.Failure<AttendanceDto>(AttendanceErrors.InvalidQRCode);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure<AttendanceDto>(OpportunityErrors.NotFound);

        var application = await context.VolunteersInOpportunities
            .FirstOrDefaultAsync(a => a.OpportunityId == opportunityId
                                      && a.VolunteerId == volunteerId
                                      && a.Status == VolunteerOpportunityStatus.Approved);

        if (application is null)
            return Result.Failure<AttendanceDto>(AttendanceErrors.NotApprovedVolunteer);

        var attendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a => a.OpportunityId == opportunityId
                                      && a.VolunteerId == volunteerId
                                      && a.CheckOutTime == null);

        if (attendance is null)
        {
            attendance = new Attendance
            {
                VolunteerId = volunteerId,
                CharityId = opportunity.CharityId,
                OpportunityId = opportunityId,
                CheckInTime = DateTime.UtcNow,
                Notes = notes,
                VerificationStatus = AttendanceVerificationStatus.Pending
            };

            context.Attendances.Add(attendance);
        }
        else
        {
            attendance.CheckOutTime = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(notes))
                attendance.Notes = notes;
        }

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceDto>(attendance));
    }

    public async Task<Result<AttendanceDto>> ConfirmAttendanceAsync(int attendanceId, decimal hours, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<AttendanceDto>(AuthErrors.Unauthorized);

        if (hours > 24)
            return Result.Failure<AttendanceDto>(AttendanceErrors.InvalidHours);

        var attendance = await LoadForCharityAsync(attendanceId, charityId);
        if (attendance.IsFailure)
            return Result.Failure<AttendanceDto>(attendance.Error);

        var record = attendance.Value;

        if (record.VerificationStatus != AttendanceVerificationStatus.Pending)
            return Result.Failure<AttendanceDto>(AttendanceErrors.AlreadyConfirmed);

        if (record.CheckOutTime is null)
            return Result.Failure<AttendanceDto>(AttendanceErrors.NotScanned);

        var volunteer = await context.Volunteers.FirstOrDefaultAsync(v => v.Id == record.VolunteerId);
        if (volunteer is null)
            return Result.Failure<AttendanceDto>(IdentityErrors.VolunteerNotFound);

        if (volunteer.IdentityVerifiedAt is null)
            return Result.Failure<AttendanceDto>(IdentityErrors.NotVerified);

        var creditedHours = hoursCalculator.Calculate(record.CheckInTime, record.CheckOutTime, hours);
        if (creditedHours <= 0)
            return Result.Failure<AttendanceDto>(AttendanceErrors.InvalidHours);

        record.VerificationStatus = AttendanceVerificationStatus.Confirmed;
        record.ConfirmedHours = creditedHours;
        record.ConfirmedAt = DateTime.UtcNow;
        record.RejectionReason = null;

        volunteer.TotalVolunteerHours += (int)creditedHours;
        volunteer.HoursForOpportunities = (volunteer.HoursForOpportunities ?? 0) + (int)creditedHours;

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceDto>(record));
    }

    public async Task<Result<AttendanceDto>> RejectAttendanceAsync(int attendanceId, string reason, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<AttendanceDto>(AuthErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure<AttendanceDto>(AttendanceErrors.InvalidHours);

        var attendance = await LoadForCharityAsync(attendanceId, charityId);
        if (attendance.IsFailure)
            return Result.Failure<AttendanceDto>(attendance.Error);

        var record = attendance.Value;

        if (record.VerificationStatus != AttendanceVerificationStatus.Pending)
            return Result.Failure<AttendanceDto>(AttendanceErrors.AlreadyConfirmed);

        record.VerificationStatus = AttendanceVerificationStatus.Rejected;
        record.RejectionReason = reason;
        record.ConfirmedAt = DateTime.UtcNow;
        record.ConfirmedHours = null;

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceDto>(record));
    }

    public async Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<VolunteerAttendanceRecordResponse>(AuthErrors.Unauthorized);

        var attendances = await context.Attendances
            .Where(a => a.VolunteerId == volunteerId && a.OpportunityId != null)
            .ToListAsync();

        var confirmed = attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed);
        var rejected = attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Rejected);
        var pending = attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Pending);
        var totalHours = attendances.Sum(a => a.ConfirmedHours ?? 0);

        var rate = attendances.Count == 0 ? 0 : Math.Round((double)confirmed / attendances.Count * 100, 1);

        return Result.Success(new VolunteerAttendanceRecordResponse(
            volunteerId, attendances.Count, confirmed, rejected, pending, totalHours, rate));
    }

    private async Task<Result<Attendance>> LoadForCharityAsync(int attendanceId, string charityId)
    {
        var record = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a => a.Id == attendanceId);

        if (record is null)
            return Result.Failure<Attendance>(AttendanceErrors.NotFound);

        if (record.CharityId != charityId)
            return Result.Failure<Attendance>(AttendanceErrors.NotYourEvent);

        return Result.Success(record);
    }

    public async Task<Result<List<AttendanceDto>>> GetPendingAttendanceAsync(int opportunityId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<AttendanceDto>>(AuthErrors.Unauthorized);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure<List<AttendanceDto>>(OpportunityErrors.NotFound);

        if (opportunity.CharityId != charityId)
            return Result.Failure<List<AttendanceDto>>(OpportunityErrors.UnauthorizedAction);

        var pending = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .Where(a => a.OpportunityId == opportunityId
                        && a.VerificationStatus == AttendanceVerificationStatus.Pending)
            .OrderBy(a => a.CheckInTime)
            .ToListAsync();

        return Result.Success(pending.Select(mapper.Map<AttendanceDto>).ToList());
    }

    public async Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordForCharityAsync(
        string volunteerId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<VolunteerAttendanceRecordResponse>(AuthErrors.Unauthorized);

        
        
        var isConnected = await context.VolunteersInOpportunities
                              .AnyAsync(a => a.VolunteerId == volunteerId &&
                                             context.Opportunities.Any(o => o.Id == a.OpportunityId &&
                                                                            o.CharityId == charityId))
                          || await context.VolunteerInCharities
                              .AnyAsync(m => m.VolunteerId == volunteerId && m.CharityId == charityId)
                          || await context.Attendances
                              .AnyAsync(a => a.VolunteerId == volunteerId && a.CharityId == charityId);

        if (!isConnected)
            return Result.Failure<VolunteerAttendanceRecordResponse>(AttendanceErrors.NotYourEvent);

        return await GetVolunteerRecordAsync(volunteerId);
    }

    public async Task<Result<AttendanceDto>> AddProofsAsync(int attendanceId, IReadOnlyList<ImageUpload> images,
        string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<AttendanceDto>(AuthErrors.Unauthorized);

        if (images.Count == 0)
            return Result.Failure<AttendanceDto>(AttendanceErrors.NoProofsSupplied);

        var attendance = await context.Attendances
            .Include(a => a.Proofs)
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a => a.Id == attendanceId);

        if (attendance is null)
            return Result.Failure<AttendanceDto>(AttendanceErrors.NotFound);

        if (attendance.VolunteerId != volunteerId)
            return Result.Failure<AttendanceDto>(AttendanceErrors.NotYourEvent);

        if (attendance.VerificationStatus != AttendanceVerificationStatus.Pending)
            return Result.Failure<AttendanceDto>(AttendanceErrors.AlreadyConfirmed);

        if (attendance.Proofs.Count + images.Count > 3)
            return Result.Failure<AttendanceDto>(AttendanceErrors.TooManyProofs);

        foreach (var image in images)
        {
            var saved = await imageService.SaveAsync(image);
            if (saved.IsFailure)
                return Result.Failure<AttendanceDto>(saved.Error);

            attendance.Proofs.Add(new AttendanceProof
            {
                ImageUrl = saved.Value,
                UploadedAt = DateTime.UtcNow
            });
        }

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceDto>(attendance));
    }
}
