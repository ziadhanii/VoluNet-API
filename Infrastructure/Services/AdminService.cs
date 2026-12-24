using Core.Contracts.Requests.Admin;

using Core.Contracts.Requests.Admin;
namespace Infrastructure.Services;

public class AdminService(
    IUnitOfWork unitOfWork,
    UserManager<AppUser> userManager,
    INotificationDispatcher notificationDispatcher) : IAdminService
{
    public async Task<Result<List<AdminAccountResponse>>> GetCharitiesAsync()
    {
        var charities = await unitOfWork.Repository<Charity>()
            .GetAllWithSpecAsync(new AllCharitiesForAdminSpecification());

        var result = charities
            .Select(c => new AdminAccountResponse(c.Id, c.User.FullName, c.User.Email ?? string.Empty,
                c.User.PhoneNumber ?? string.Empty, c.IsDeleted, c.CreatedAt,
                c.VolunteerOpportunities.Count))
            .ToList();

        return Result.Success(result);
    }

    public async Task<Result<List<AdminAccountResponse>>> GetVolunteersAsync()
    {
        var volunteers = await unitOfWork.Repository<Volunteer>()
            .GetAllWithSpecAsync(new AllVolunteersForAdminSpecification());

        var result = volunteers
            .Select(v => new AdminAccountResponse(v.Id, v.User.FullName, v.User.Email ?? string.Empty,
                v.User.PhoneNumber ?? string.Empty, v.IsDeleted, v.CreatedAt,
                v.VolunteerInOpportunities.Count))
            .ToList();

        return Result.Success(result);
    }

    public async Task<Result> SuspendCharityAsync(string charityId, string reason)
        => await SuspendAsync(charityId, reason, Roles.Charity);

    public async Task<Result> SuspendVolunteerAsync(string volunteerId, string reason)
        => await SuspendAsync(volunteerId, reason, Roles.Volunteer);

    public async Task<Result> RemoveOpportunityAsync(int opportunityId, string reason)
    {
        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure(OpportunityErrors.NotFound);

        unitOfWork.Repository<Opportunity>().Delete(opportunity);
        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            opportunity.CharityId,
            "إيقاف فرصة",
            $"تم إيقاف الفرصة: {opportunity.Title}. السبب: {reason}"));

        return Result.Success();
    }

    private async Task<Result> SuspendAsync(string userId, string reason, string role)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return Result.Failure(AuthErrors.UserNotFound);

        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(role))
            return Result.Failure(AuthErrors.UserNotFound);

        
        
        var deleted = await userManager.DeleteAsync(user);
        if (!deleted.Succeeded)
            return Result.Failure(new Error("Admin.SuspendFailed", "The account could not be suspended.", 500));

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            userId,
            "إيقاف الحساب",
            $"تم إيقاف حسابك. السبب: {reason}"));

        return Result.Success();
    }

    public async Task<Result> ApproveCharityAsync(string charityId)
        => await DecideVerificationAsync(charityId, CharityVerificationStatus.Approved, null);

    public async Task<Result> RejectCharityAsync(string charityId, string reason)
        => await DecideVerificationAsync(charityId, CharityVerificationStatus.Rejected, reason);

    private async Task<Result> DecideVerificationAsync(string charityId, CharityVerificationStatus decision,
        string? reason)
    {
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound);

        if (charity.VerificationStatus != CharityVerificationStatus.Pending)
            return Result.Failure(new Error("Admin.NothingToDecide",
                "This charity has no verification request waiting.", 400));

        charity.VerificationStatus = decision;
        charity.VerificationDecidedAt = DateTime.UtcNow;
        charity.VerificationReason = reason;

        unitOfWork.Repository<Charity>().Update(charity);
        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            charityId,
            decision == CharityVerificationStatus.Approved ? "تم توثيق الجمعية" : "رفض توثيق الجمعية",
            decision == CharityVerificationStatus.Approved
                ? "تم توثيق جمعيتك، ويمكنك الآن نشر الفرص."
                : $"تم رفض طلب التوثيق. السبب: {reason}"));

        return Result.Success();
    }

    public async Task<Result<AdminCharityDetailResponse>> GetCharityAsync(string charityId)
    {
        var charity = await unitOfWork.Repository<Charity>()
            .GetEntityByIdWithSpecAsync(new CharityForAdminSpecification(charityId));

        if (charity is null)
            return Result.Failure<AdminCharityDetailResponse>(CharityErrors.NotFound);

        return Result.Success(new AdminCharityDetailResponse(
            charity.Id, charity.User.FullName, charity.User.Email ?? string.Empty,
            charity.User.PhoneNumber ?? string.Empty, charity.User.Address, charity.RegistrationNumber,
            charity.VerificationStatus.ToString(), charity.VerificationDocumentUrl,
            charity.IsDeleted, charity.CreatedAt, charity.VolunteerOpportunities.Count,
            charity.VolunteerCharities.Count));
    }

    public async Task<Result<AdminVolunteerDetailResponse>> GetVolunteerAsync(string volunteerId)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerForAdminSpecification(volunteerId));

        if (volunteer is null)
            return Result.Failure<AdminVolunteerDetailResponse>(VolunteerErrors.NotFound);

        var attendances = await unitOfWork.Repository<Attendance>()
            .GetAllWithSpecAsync(new ConfirmedAttendanceForVolunteerSpecification(volunteerId));

        return Result.Success(new AdminVolunteerDetailResponse(
            volunteer.Id, volunteer.User.FullName, volunteer.User.Email ?? string.Empty,
            volunteer.User.PhoneNumber ?? string.Empty, volunteer.City, volunteer.IsDeleted, volunteer.CreatedAt,
            volunteer.VolunteerInOpportunities.Count, attendances.Count,
            attendances.Sum(a => a.ConfirmedHours ?? 0)));
    }

    public async Task<Result> RestoreCharityAsync(string charityId)
        => await RestoreAsync(charityId, Roles.Charity);

    public async Task<Result> RestoreVolunteerAsync(string volunteerId)
        => await RestoreAsync(volunteerId, Roles.Volunteer);

    public async Task<Result<PaginatedList<AdminOpportunityResponse>>> GetOpportunitiesAsync(
        AdminOpportunityFilterRequest request)
    {
        var specification = new AdminOpportunitiesSpecification(request);
        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specification);
        var total = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(specification);

        var data = opportunities
            .Select(o => new AdminOpportunityResponse(o.Id, o.Title, o.CharityId, o.Charity.User.FullName,
                o.StartDate, o.EndDate, o.IsDeleted, o.VolunteerOpportunities.Count))
            .ToList();

        return Result.Success(new PaginatedList<AdminOpportunityResponse>(data, request.Page, total,
            request.PageSize));
    }

    public async Task<Result> RestoreOpportunityAsync(int opportunityId)
    {
        var opportunity = await unitOfWork.Repository<Opportunity>()
            .GetEntityByIdWithSpecAsync(new OpportunityForAdminSpecification(opportunityId));

        if (opportunity is null)
            return Result.Failure(OpportunityErrors.NotFound);

        if (!opportunity.IsDeleted)
            return Result.Success();

        opportunity.IsDeleted = false;
        opportunity.DeletedAt = null;

        unitOfWork.Repository<Opportunity>().Update(opportunity);
        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            opportunity.CharityId,
            "إعادة فرصة",
            $"تم إعادة الفرصة: {opportunity.Title}."));

        return Result.Success();
    }

    public async Task<Result<AdminStatisticsResponse>> GetStatisticsAsync()
    {
        var charities = await unitOfWork.Repository<Charity>()
            .GetAllWithSpecAsync(new AllCharitiesForAdminSpecification());
        var volunteers = await unitOfWork.Repository<Volunteer>()
            .GetAllWithSpecAsync(new AllVolunteersForAdminSpecification());
        var opportunities = await unitOfWork.Repository<Opportunity>()
            .GetAllWithSpecAsync(new AllOpportunitiesForAdminSpecification());
        var applications = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetAllWithSpecAsync(new AllApplicationsForAdminSpecification());
        var attendances = await unitOfWork.Repository<Attendance>()
            .GetAllWithSpecAsync(new AllAttendanceForAdminSpecification());

        return Result.Success(new AdminStatisticsResponse(
            charities.Count,
            charities.Count(c => c.VerificationStatus == CharityVerificationStatus.Approved),
            volunteers.Count,
            opportunities.Count,
            applications.Count(a => a.Status == VolunteerOpportunityStatus.Pending),
            applications.Count(a => a.Status == VolunteerOpportunityStatus.Approved),
            attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Confirmed),
            attendances.Count(a => a.VerificationStatus == AttendanceVerificationStatus.Pending),
            attendances.Sum(a => a.ConfirmedHours ?? 0)));
    }

    private async Task<Result> RestoreAsync(string userId, string role)
    {
        var user = await userManager.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return Result.Failure(AuthErrors.UserNotFound);

        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Contains(role))
            return Result.Failure(AuthErrors.UserNotFound);

        if (!user.IsDeleted)
            return Result.Success();

        user.IsDeleted = false;
        user.DeletedAt = null;

        var updated = await userManager.UpdateAsync(user);
        if (!updated.Succeeded)
            return Result.Failure(new Error("Admin.RestoreFailed", "The account could not be restored.", 500));

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            userId,
            "إعادة تنشيط الحساب",
            "تم إعادة تنشيط حسابك، ويمكنك استخدام المنصة من جديد."));

        return Result.Success();
    }

    public async Task<Result<PaginatedList<AuditEntryResponse>>> GetAuditTrailAsync(AuditFilterRequest request)
    {
        var specification = new AuditEntriesSpecification(request);
        var entries = await unitOfWork.Repository<AuditEntry>().GetAllWithSpecAsync(specification);
        var total = await unitOfWork.Repository<AuditEntry>().GetCountWithSpecAsync(specification);

        var data = entries
            .Select(e => new AuditEntryResponse(e.Id, e.EntityName, e.EntityKey, e.Action, e.UserId, e.Timestamp))
            .ToList();

        return Result.Success(new PaginatedList<AuditEntryResponse>(data, request.Page, total, request.PageSize));
    }

    public async Task<Result<List<AdminRewardResponse>>> GetRewardsAsync()
    {
        var rewards = await unitOfWork.Repository<Reward>()
            .GetAllWithSpecAsync(new AllRewardsForAdminSpecification());

        var result = rewards
            .Select(r => new AdminRewardResponse(r.Id, r.Name, r.Description, r.PointsRequired, r.PictureUrl,
                r.IsDeleted, r.VolunteerRewards.Count(vr => vr.IsRedeemed)))
            .ToList();

        return Result.Success(result);
    }

    public Task<Result<AdminLookupsResponse>> GetLookupsAsync()
    {
        static List<AdminLookupValue> Values<TEnum>() where TEnum : struct, Enum
            => Enum.GetValues<TEnum>()
                .Select(v => new AdminLookupValue(Convert.ToInt32(v), v.ToString()))
                .ToList();

        var lookups = new AdminLookupsResponse(
            Values<CategoryTypeEnum>(),
            Values<Governorate>(),
            Values<GenderType>(),
            Values<EducationType>(),
            Values<InterestType>());

        return Task.FromResult(Result.Success(lookups));
    }

    public async Task<Result<List<OpportunityReportResponse>>> GetReportsAsync(OpportunityReportStatus? status)
    {
        var reports = await unitOfWork.Repository<OpportunityReport>()
            .GetAllWithSpecAsync(new OpportunityReportsSpecification(status));

        var data = reports
            .Select(r => new OpportunityReportResponse(
                r.Id,
                r.OpportunityId,
                r.Opportunity.Title,
                r.VolunteerId,
                r.Volunteer.User.FullName,
                r.Reason,
                r.Details,
                r.Status,
                r.CreatedAt,
                r.ReviewedAt))
            .ToList();

        return Result.Success(data);
    }

    public async Task<Result> UpdateReportStatusAsync(int id, OpportunityReportStatus status)
    {
        var report = await unitOfWork.Repository<OpportunityReport>().GetByIdAsync(id);
        if (report is null)
            return Result.Failure(OpportunityReportErrors.NotFound);

        report.Status = status;
        report.ReviewedAt = status == OpportunityReportStatus.Open ? null : DateTime.UtcNow;

        unitOfWork.Repository<OpportunityReport>().Update(report);
        await unitOfWork.CompleteAsync();

        return Result.Success();
    }
}
