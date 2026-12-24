namespace Infrastructure.Services;

public class AttendanceVerificationService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IVolunteerHoursCalculator hoursCalculator,
    IImageService imageService) : IAttendanceVerificationService
{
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

        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(record.VolunteerId));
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

    private async Task<Result<Attendance>> LoadForCharityAsync(int attendanceId, string charityId)
    {
        var record = await unitOfWork.Repository<Attendance>()
            .GetEntityByIdWithSpecAsync(new AttendanceWithVolunteerAndCharityByIdSpecification(attendanceId));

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

        var pending = await unitOfWork.Repository<Attendance>()
            .GetAllWithSpecAsync(new PendingAttendancesForOpportunitySpecification(opportunityId));

        return Result.Success(pending.Select(mapper.Map<AttendanceResponse>).ToList());
    }

    public async Task<Result<AttendanceResponse>> AddProofsAsync(int attendanceId, IReadOnlyList<ImageUpload> images,
        string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<AttendanceResponse>(AuthErrors.Unauthorized);

        if (images.Count == 0)
            return Result.Failure<AttendanceResponse>(AttendanceErrors.NoProofsSupplied);

        var attendance = await unitOfWork.Repository<Attendance>()
            .GetEntityByIdWithSpecAsync(new AttendanceWithProofsByIdSpecification(attendanceId));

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
}
