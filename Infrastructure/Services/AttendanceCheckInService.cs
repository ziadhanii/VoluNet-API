using Core.Contracts.Requests.Attendance;

namespace Infrastructure.Services;

public class AttendanceCheckInService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAttendanceQrService qrService,
    IQRCodeService qrCodeService,
    INotificationDispatcher notificationDispatcher) : IAttendanceCheckInService
{
    public async Task<Result<AttendanceResponse>> CheckInAsync(string volunteerId, string charityId, string? notes = null)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<AttendanceResponse>(VolunteerErrors.NotFound);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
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

        await unitOfWork.Repository<Attendance>().AddAsync(attendance);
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
        var currentAttendance = await unitOfWork.Repository<Attendance>()
            .GetFirstWithSpecAsync(new OpenAttendanceSpecification(volunteerId, charityId));

        if (currentAttendance is null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NoActiveCheckIn);

        if (currentAttendance.CheckInTime > DateTime.UtcNow)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.InvalidCheckInTime);

        currentAttendance.CheckOutTime = DateTime.UtcNow;
        currentAttendance.Notes = notes;
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<AttendanceResponse>(currentAttendance));
    }

    private async Task<AttendanceResponse?> GetCurrentAttendanceAsync(string volunteerId, string charityId)
    {
        var attendance = await unitOfWork.Repository<Attendance>()
            .GetFirstWithSpecAsync(new OpenAttendanceSpecification(volunteerId, charityId));

        return attendance is not null ? mapper.Map<AttendanceResponse>(attendance) : null;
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

        var application = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetFirstWithSpecAsync(new ApprovedApplicationSpecification(volunteerId, opportunityId));

        if (application is null)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NotApprovedVolunteer);

        var attendance = await unitOfWork.Repository<Attendance>()
            .GetFirstWithSpecAsync(new OpenEventAttendanceSpecification(opportunityId, volunteerId));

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

            await unitOfWork.Repository<Attendance>().AddAsync(attendance);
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
}
