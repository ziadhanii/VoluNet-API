using System.Text;
using Core.Contracts.Requests.Attendance;

using Core.Contracts.Requests.Attendance;
namespace Infrastructure.Services;

public class AttendanceService(
    Taw3nyContext context,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAttendanceQrService qrService,
    INotificationDispatcher notificationDispatcher,
    IVolunteerHoursCalculator hoursCalculator,
    IImageService imageService,
    IQRCodeService qrCodeService)
    : IAttendanceService
{
    public async Task<Result<byte[]>> ExportOpportunityReportAsync(int opportunityId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<byte[]>(AuthErrors.Unauthorized);

        var opportunity = await context.Opportunities
            .FirstOrDefaultAsync(o => o.Id == opportunityId);

        if (opportunity is null)
            return Result.Failure<byte[]>(OpportunityErrors.NotFound);

        if (opportunity.CharityId != charityId)
            return Result.Failure<byte[]>(AttendanceErrors.NotYourEvent);

        var records = await context.Attendances
            .AsNoTracking()
            .Where(a => a.OpportunityId == opportunityId)
            .Include(a => a.Volunteer)
            .OrderBy(a => a.CheckInTime)
            .ToListAsync();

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

    public async Task<Result<AttendanceResponse>> CheckInAsync(string volunteerId, string charityId, string? notes = null)
    {
        var volunteer = await context.Volunteers.FindAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<AttendanceResponse>(VolunteerErrors.NotFound);

        var charity = await context.Charities.FindAsync(charityId);
        if (charity is null)
            return Result.Failure<AttendanceResponse>(CharityErrors.NotFound);

        var currentAttendance = await GetCurrentAttendanceAsync(volunteerId, charityId);
        if (currentAttendance is not null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.AlreadyCheckedIn);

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

        return Result.Success(mapper.Map<AttendanceResponse>(attendance));
    }

    public async Task<Result<AttendanceResponse>> CheckOutAsync(string volunteerId, string charityId, string? notes = null)
    {
        var currentAttendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a =>
                a.VolunteerId == volunteerId &&
                a.CharityId == charityId &&
                a.CheckOutTime == null);

        if (currentAttendance is null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NoActiveCheckIn);

        if (currentAttendance.CheckInTime > DateTime.UtcNow)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.InvalidCheckInTime);

        currentAttendance.CheckOutTime = DateTime.UtcNow;
        currentAttendance.Notes = notes;
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceResponse>(currentAttendance));
    }

    public async Task<Result<(IEnumerable<AttendanceResponse> Attendances, int TotalCount)>> GetVolunteerAttendanceAsync(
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

    public async Task<Result<(IEnumerable<AttendanceResponse> Attendances, int TotalCount)>> GetCharityAttendanceAsync(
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

    public async Task<AttendanceResponse?> GetCurrentAttendanceAsync(string volunteerId, string charityId)
    {
        var attendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a =>
                a.VolunteerId == volunteerId &&
                a.CharityId == charityId &&
                a.CheckOutTime == null);

        return attendance is not null ? mapper.Map<AttendanceResponse>(attendance) : null;
    }

    private async Task<(IEnumerable<AttendanceResponse> Attendances, int TotalCount)> GetPagedAttendanceAsync(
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

        return (attendances.Select(attendance => mapper.Map<AttendanceResponse>(attendance)), totalCount);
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

    public async Task<Result<AttendanceResponse>> ScanEventAsync(string payload, string? volunteerId, string? notes = null)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<AttendanceResponse>(AuthErrors.Unauthorized);

        if (!qrService.TryReadPayload(payload, out var opportunityId))
            return Result.Failure<AttendanceResponse>(AttendanceErrors.InvalidQRCode);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure<AttendanceResponse>(OpportunityErrors.NotFound);

        var application = await context.VolunteersInOpportunities
            .FirstOrDefaultAsync(a => a.OpportunityId == opportunityId
                                      && a.VolunteerId == volunteerId
                                      && a.Status == VolunteerOpportunityStatus.Approved);

        if (application is null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NotApprovedVolunteer);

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

        return Result.Success(mapper.Map<AttendanceResponse>(attendance));
    }

    public async Task<Result<AttendanceResponse>> ConfirmAttendanceAsync(int attendanceId, decimal hours, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<AttendanceResponse>(AuthErrors.Unauthorized);

        if (hours > 24)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.InvalidHours);

        var attendance = await LoadForCharityAsync(attendanceId, charityId);
        if (attendance.IsFailure)
            return Result.Failure<AttendanceResponse>(attendance.Error);

        var record = attendance.Value;

        if (record.VerificationStatus != AttendanceVerificationStatus.Pending)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.AlreadyConfirmed);

        if (record.CheckOutTime is null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NotScanned);

        var volunteer = await context.Volunteers.FirstOrDefaultAsync(v => v.Id == record.VolunteerId);
        if (volunteer is null)
            return Result.Failure<AttendanceResponse>(IdentityErrors.VolunteerNotFound);

        if (volunteer.IdentityVerifiedAt is null)
            return Result.Failure<AttendanceResponse>(IdentityErrors.NotVerified);

        var creditedHours = hoursCalculator.Calculate(record.CheckInTime, record.CheckOutTime, hours);
        if (creditedHours <= 0)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.InvalidHours);

        record.VerificationStatus = AttendanceVerificationStatus.Confirmed;
        record.ConfirmedHours = creditedHours;
        record.ConfirmedAt = DateTime.UtcNow;
        record.RejectionReason = null;

        volunteer.TotalVolunteerHours += (int)creditedHours;
        volunteer.HoursForOpportunities = (volunteer.HoursForOpportunities ?? 0) + (int)creditedHours;

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceResponse>(record));
    }

    public async Task<Result<AttendanceResponse>> RejectAttendanceAsync(int attendanceId, string reason, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<AttendanceResponse>(AuthErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure<AttendanceResponse>(AttendanceErrors.InvalidHours);

        var attendance = await LoadForCharityAsync(attendanceId, charityId);
        if (attendance.IsFailure)
            return Result.Failure<AttendanceResponse>(attendance.Error);

        var record = attendance.Value;

        if (record.VerificationStatus != AttendanceVerificationStatus.Pending)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.AlreadyConfirmed);

        record.VerificationStatus = AttendanceVerificationStatus.Rejected;
        record.RejectionReason = reason;
        record.ConfirmedAt = DateTime.UtcNow;
        record.ConfirmedHours = null;

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceResponse>(record));
    }

    public async Task<Result<VolunteerAttendanceRecordResponse>> GetVolunteerRecordAsync(string? volunteerId)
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

        var volunteer = await context.Volunteers.FirstOrDefaultAsync(v => v.Id == volunteerId);

        return Result.Success(new VolunteerAttendanceRecordResponse(
            volunteerId, attendances.Count, confirmed, rejected, pending, totalHours, rate,
            volunteer?.IdentityVerifiedAt is not null, volunteer?.IdentityVerifiedAt));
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

    public async Task<Result<List<AttendanceResponse>>> GetPendingAttendanceAsync(int opportunityId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<AttendanceResponse>>(AuthErrors.Unauthorized);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure<List<AttendanceResponse>>(OpportunityErrors.NotFound);

        if (opportunity.CharityId != charityId)
            return Result.Failure<List<AttendanceResponse>>(OpportunityErrors.UnauthorizedAction);

        var pending = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .Where(a => a.OpportunityId == opportunityId
                        && a.VerificationStatus == AttendanceVerificationStatus.Pending)
            .OrderBy(a => a.CheckInTime)
            .ToListAsync();

        return Result.Success(pending.Select(mapper.Map<AttendanceResponse>).ToList());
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

    public async Task<Result<AttendanceResponse>> AddProofsAsync(int attendanceId, IReadOnlyList<ImageUpload> images,
        string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<AttendanceResponse>(AuthErrors.Unauthorized);

        if (images.Count == 0)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NoProofsSupplied);

        var attendance = await context.Attendances
            .Include(a => a.Proofs)
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a => a.Id == attendanceId);

        if (attendance is null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NotFound);

        if (attendance.VolunteerId != volunteerId)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NotYourEvent);

        if (attendance.VerificationStatus != AttendanceVerificationStatus.Pending)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.AlreadyConfirmed);

        if (attendance.Proofs.Count + images.Count > 3)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.TooManyProofs);

        foreach (var image in images)
        {
            var saved = await imageService.SaveAsync(image);
            if (saved.IsFailure)
                return Result.Failure<AttendanceResponse>(saved.Error);

            attendance.Proofs.Add(new AttendanceProof
            {
                ImageUrl = saved.Value,
                UploadedAt = DateTime.UtcNow
            });
        }

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceResponse>(attendance));
    }

    public async Task<Result<QrCodeScanResponse>> ScanCharityQrAsync(QrCodeScanRequest request, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<QrCodeScanResponse>(AuthErrors.Unauthorized);

        var isValid = await qrCodeService.ValidateQRCodeAsync(request.QRCodeData, volunteerId);
        if (!isValid)
            return Result.Failure<QrCodeScanResponse>(AttendanceErrors.InvalidQRCode);

        var charityId = request.QRCodeData.Split('|')[0];

        var currentAttendance = await GetCurrentAttendanceAsync(volunteerId, charityId);

        var result = currentAttendance is null
            ? await CheckInAsync(volunteerId, charityId, request.Notes)
            : await CheckOutAsync(volunteerId, charityId, request.Notes);

        if (result.IsFailure)
            return Result.Failure<QrCodeScanResponse>(result.Error);

        var message = currentAttendance is null ? "Checked in successfully" : "Checked out successfully";

        return Result.Success(new QrCodeScanResponse(message, result.Value!));
    }

    public async Task<Result<PagedResponse<AttendanceResponse>>> GetAttendanceAsync(AttendanceFilterRequest request,
        string? userId, bool isVolunteer)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<PagedResponse<AttendanceResponse>>(AuthErrors.Unauthorized);

        if (isVolunteer)
        {
            var volunteerResult = await GetVolunteerAttendanceAsync(
                userId, request.StartDate, request.EndDate, request.Page, request.PageSize);

            return volunteerResult.IsSuccess
                ? Result.Success(new PagedResponse<AttendanceResponse>(volunteerResult.Value.Attendances,
                    volunteerResult.Value.TotalCount))
                : Result.Failure<PagedResponse<AttendanceResponse>>(volunteerResult.Error);
        }

        var charityResult = await GetCharityAttendanceAsync(
            userId, request.StartDate, request.EndDate, request.Page, request.PageSize);

        return charityResult.IsSuccess
            ? Result.Success(new PagedResponse<AttendanceResponse>(charityResult.Value.Attendances,
                charityResult.Value.TotalCount))
            : Result.Failure<PagedResponse<AttendanceResponse>>(charityResult.Error);
    }
}
