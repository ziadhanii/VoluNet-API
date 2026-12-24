using Core.Contracts.Requests.VolunteerOpportunity;

namespace Infrastructure.Services;

public class VolunteerApplicationService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IAttendanceRecordService attendanceRecordService)
    : IVolunteerApplicationService
{
    public async Task<Result<List<VolunteerOpportunityResponse>>> GetCharityApplicationsAsync(
        VolunteerApplicationFilterRequest request, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<VolunteerOpportunityResponse>>(AuthErrors.Unauthorized);

        var status = request.Status ?? VolunteerOpportunityStatus.Pending;

        var repo = unitOfWork.Repository<VolunteerInOpportunity>();
        var specification = new VolunteerOpportunitySpecification(charityId: charityId, status: status, withoutPagination: true);

        var applications = await repo.GetAllWithSpecAsync(specification);

        return Result.Success(mapper.Map<IReadOnlyList<VolunteerOpportunityResponse>>(applications).ToList());
    }

    public async Task<Result<PaginatedList<OpportunityApplicationResponse>>> GetVolunteerApplicationsAsync(
        PagedRequest specificationParams, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityApplicationResponse>>(AuthErrors.Unauthorized);

        var specification = new VolunteerOpportunitySpecification(specificationParams, volunteerId: volunteerId,
            status: VolunteerOpportunityStatus.Pending);
        var volunteerOpportunities = await unitOfWork.Repository<VolunteerInOpportunity>().GetAllWithSpecAsync(specification);

        if (!volunteerOpportunities.Any())
            return Result.Failure<PaginatedList<OpportunityApplicationResponse>>(VolunteerApplicationErrors.NoneFound);

        var opportunityDetails = mapper.Map<List<OpportunityApplicationResponse>>(volunteerOpportunities);
        var totalCount = await unitOfWork.Repository<VolunteerInOpportunity>().GetCountWithSpecAsync(specification);

        return Result.Success(new PaginatedList<OpportunityApplicationResponse>(opportunityDetails,
            specificationParams.Page, totalCount, specificationParams.PageSize));
    }

    public async Task<Result> SubmitApplicationAsync(int opportunityId, string? volunteerId, string? volunteerName)
    {
        if (opportunityId <= 0)
            return Result.Failure(VolunteerApplicationErrors.InvalidOpportunityId);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity == null)
            return Result.Failure(OpportunityErrors.NotFound);

        if (opportunity.EndDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return Result.Failure(VolunteerApplicationErrors.OpportunityUnavailable);

        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var existingApplication = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetEntityByIdWithSpecAsync(
                new VolunteerApplicationByVolunteerAndOpportunitySpecification(volunteerId, opportunityId));

        if (existingApplication != null)
            return Result.Failure(VolunteerApplicationErrors.AlreadyApplied);

        var specification = new VolunteerOpportunitySpecification(volunteerId: volunteerId, opportunityId: opportunityId);
        var currentVolunteerCount = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(specification);

        if (currentVolunteerCount >= opportunity.MaxVolunteers)
            return Result.Failure(VolunteerApplicationErrors.OpportunityFull);

        var application = new VolunteerInOpportunity
        {
            OpportunityId = opportunityId,
            VolunteerId = volunteerId,
            ApplicationDate = DateTime.UtcNow,
            Status = VolunteerOpportunityStatus.Pending
        };

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);

        application.Raise(new ApplicationSubmittedEvent(opportunity.CharityId,
            charity?.User.FullName ?? "الجمعية غير محددة", volunteerId, volunteerName, opportunity.Title,
            charity?.User.PictureUrl));

        await unitOfWork.Repository<VolunteerInOpportunity>().AddAsync(application);
        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public Task<Result> ApproveApplicationAsync(int id, string? charityId)
        => UpdateApplicationStatusAsync(
            id,
            charityId,
            VolunteerOpportunityStatus.Approved,
            VolunteerApplicationErrors.AlreadyApproved,
            "قبول طلب تطوع",
            "تم قبول طلبك للتطوع في الفرصة: ");

    public Task<Result> RejectApplicationAsync(int id, string? charityId)
        => UpdateApplicationStatusAsync(
            id,
            charityId,
            VolunteerOpportunityStatus.Rejected,
            VolunteerApplicationErrors.AlreadyRejected,
            "رفض طلب تطوع",
            "تم رفض طلبك للتطوع في الفرصة: ");

    public async Task<Result> SetRejectionReasonAsync(int id, RejectionReasonRequest request)
    {
        var specification = new VolunteerOpportunitySpecification(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(specification);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Rejected)
            return Result.Failure(VolunteerApplicationErrors.OnlyRejectedCanUpdateReason);

        volunteerApplication.RejectionReason = request.RejectionReason;
        unitOfWork.Repository<VolunteerInOpportunity>().Update(volunteerApplication);
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);

        volunteerApplication.Raise(new ApplicationRejectionReasonSetEvent(volunteerApplication.VolunteerId,
            volunteerApplication.Volunteer.User.FullName, charity?.Id,
            charity?.User.FullName ?? "الجمعية غير محددة", volunteerApplication.Opportunity.Title));

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result> CancelApplicationAsync(int applicationId, string? volunteerId, string? volunteerName)
    {
        if (applicationId <= 0)
            return Result.Failure(VolunteerApplicationErrors.InvalidOpportunityId);

        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var application = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetEntityByIdWithSpecAsync(new VolunteerApplicationByIdSpecification(applicationId, volunteerId));

        if (application == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        var opportunity = application.Opportunity;

        if (application.Status != VolunteerOpportunityStatus.Pending)
            return Result.Failure(VolunteerApplicationErrors.CannotCancelNonPending);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);

        application.Raise(new ApplicationCancelledEvent(opportunity.CharityId,
            charity?.User.FullName ?? "الجمعية غير محددة", volunteerId, volunteerName, opportunity.Title));

        unitOfWork.Repository<VolunteerInOpportunity>().Delete(application);
        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result> RateVolunteerAsync(int id, RateVolunteerRequest request)
    {
        var rating = request.Rating;

        var specification = new VolunteerOpportunitySpecification(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(specification);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Approved)
            return Result.Failure(VolunteerApplicationErrors.OnlyApprovedCanBeRated);

        if (volunteerApplication.Volunteer == null || volunteerApplication.Opportunity == null)
            return Result.Failure(VolunteerApplicationErrors.MissingRelatedData);

        if (volunteerApplication.Rating != null)
        {
            var oldHours = volunteerApplication.Opportunity.TotalHours * (volunteerApplication.Rating.Value / 5.0);
            volunteerApplication.Volunteer.TotalVolunteerHours -= (int)oldHours;
            volunteerApplication.Volunteer.TotalPoints -= (int)oldHours;
        }

        volunteerApplication.Rating = rating;
        var newHours = volunteerApplication.Opportunity.TotalHours * (rating / 5.0);
        volunteerApplication.Volunteer.TotalVolunteerHours += (int)newHours;
        volunteerApplication.Volunteer.TotalPoints += (int)newHours;

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.User.FullName ?? "الجمعية غير محددة";

        volunteerApplication.Raise(new VolunteerRatedEvent(volunteerApplication.VolunteerId,
            volunteerApplication.Volunteer.User.FullName, charity?.Id, charityName,
            volunteerApplication.Opportunity.Title));

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    private async Task<Result> UpdateApplicationStatusAsync(
        int id,
        string? charityId,
        VolunteerOpportunityStatus targetStatus,
        Error duplicateStatusError,
        string notificationTitle,
        string messagePrefix)
    {
        var specification = new VolunteerOpportunitySpecification(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(specification);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized);

        if (volunteerApplication.Opportunity.CharityId != charityId)
            return Result.Failure(VolunteerApplicationErrors.NotYourApplication);

        if (volunteerApplication.Status == targetStatus)
            return Result.Failure(duplicateStatusError);

        volunteerApplication.Status = targetStatus;
        if (targetStatus == VolunteerOpportunityStatus.Approved)
            volunteerApplication.RejectionReason = null;

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.User.FullName ?? "الجمعية غير محددة";

        volunteerApplication.Raise(new ApplicationStatusChangedEvent(volunteerApplication.VolunteerId,
            volunteerApplication.Volunteer.User.FullName, charity?.Id, charityName,
            volunteerApplication.Opportunity.Title, notificationTitle, messagePrefix));

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result<ApplicationVolunteerRecordResponse>> GetApplicationVolunteerRecordAsync(int id,
        string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<ApplicationVolunteerRecordResponse>(AuthErrors.Unauthorized);

        var specification = new VolunteerOpportunitySpecification(id);
        var application = await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(specification);

        if (application is null)
            return Result.Failure<ApplicationVolunteerRecordResponse>(VolunteerApplicationErrors.NotFound);

        if (application.Opportunity.CharityId != charityId)
            return Result.Failure<ApplicationVolunteerRecordResponse>(VolunteerApplicationErrors.NotYourApplication);

        var record = await attendanceRecordService.GetVolunteerRecordAsync(application.VolunteerId);
        if (record.IsFailure)
            return Result.Failure<ApplicationVolunteerRecordResponse>(record.Error);

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(application.VolunteerId);

        return Result.Success(new ApplicationVolunteerRecordResponse(
            application.Id,
            application.VolunteerId,
            volunteer?.User.FullName ?? string.Empty,
            record.Value.ScannedEvents,
            record.Value.ConfirmedEvents,
            record.Value.RejectedEvents,
            record.Value.PendingEvents,
            record.Value.TotalConfirmedHours,
            record.Value.AttendanceRate,
            record.Value.IdentityVerified,
            record.Value.IdentityVerifiedAt));
    }
}
