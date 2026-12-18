using Core.Common;
using Core.DTOs.VolunteerOpportunity;
using Core.Enums;
using Core.Errors;
using Core.Interfaces;
using Core.Specifications;
using MapsterMapper;

namespace Infrastructure.Services;

public class VolunteerApplicationService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    INotificationService notificationService)
    : IVolunteerApplicationService
{
    public async Task<Result<List<VolunteerOpportunityResponse>>> GetCharityApplicationsAsync(
        VolunteerApplicationFilterRequest request, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<VolunteerOpportunityResponse>>(AuthErrors.Unauthorized);

        var status = request.Status ?? VolunteerOpportunityStatus.Pending;

        var repo = unitOfWork.Repository<VolunteerInOpportunity>();
        var spec = new VolunteerOpportunitySpec(charityId: charityId, status: status, withoutPagination: true);

        var applications = await repo.GetAllWithSpecAsync(spec);

        return Result.Success(mapper.Map<IReadOnlyList<VolunteerOpportunityResponse>>(applications).ToList());
    }

    public async Task<Result<PaginatedList<OpportunityApplicationResponse>>> GetVolunteerApplicationsAsync(
        PagedRequest specParams, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityApplicationResponse>>(AuthErrors.Unauthorized);

        var spec = new VolunteerOpportunitySpec(specParams, volunteerId: volunteerId,
            status: VolunteerOpportunityStatus.Pending);
        var volunteerOpportunities = await unitOfWork.Repository<VolunteerInOpportunity>().GetAllWithSpecAsync(spec);

        if (!volunteerOpportunities.Any())
            return Result.Failure<PaginatedList<OpportunityApplicationResponse>>(VolunteerApplicationErrors.NoneFound);

        var opportunityDetails = mapper.Map<List<OpportunityApplicationResponse>>(volunteerOpportunities);
        var totalCount = await unitOfWork.Repository<VolunteerInOpportunity>().GetCountWithSpecAsync(spec);

        return Result.Success(new PaginatedList<OpportunityApplicationResponse>(opportunityDetails,
            specParams.Page, totalCount, specParams.PageSize));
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
            .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId && a.VolunteerId == volunteerId);

        if (existingApplication != null)
            return Result.Failure(VolunteerApplicationErrors.AlreadyApplied);

        var spec = new VolunteerOpportunitySpec(volunteerId: volunteerId, opportunityId: opportunityId);
        var currentVolunteerCount = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(spec);

        if (currentVolunteerCount >= opportunity.MaxVolunteers)
            return Result.Failure(VolunteerApplicationErrors.OpportunityFull);

        var application = new VolunteerInOpportunity
        {
            OpportunityId = opportunityId,
            VolunteerId = volunteerId,
            ApplicationDate = DateTime.UtcNow,
            Status = VolunteerOpportunityStatus.Pending
        };

        await unitOfWork.Repository<VolunteerInOpportunity>().AddAsync(application);
        await unitOfWork.CompleteAsync();

        var charityMessage = $"قام {volunteerName} بالتقديم لفرصتك: {opportunity.Title}.";
        var volunteerMessage =
            $"لقد قدمت طلبك لفرصة: '{opportunity.Title}' . نأمل أن يتم النظر في طلبك والموافقة عليه قريبًا. شكرًا لاهتمامك ومشاركتك.";

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);
        var charityName = charity?.User.FullName ?? "الجمعية غير محددة";

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = opportunity.CharityId,
            ReceiverName = charityName,
            SenderId = volunteerId,
            SenderName = volunteerName,
            Message = charityMessage,
            Title = "طلب تطوع جديد",
        });

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerId,
            ReceiverName = volunteerName,
            SenderId = opportunity.CharityId,
            SenderName = charityName,
            SenderPictureUrl = charity?.User.PictureUrl,
            Title = "تقديم طلب تطوع",
            Message = volunteerMessage,
        });

        return Result.Success();
    }

    public Task<Result> ApproveApplicationAsync(int id)
        => UpdateApplicationStatusAsync(
            id,
            VolunteerOpportunityStatus.Approved,
            VolunteerApplicationErrors.AlreadyApproved,
            "قبول طلب تطوع",
            "تم قبول طلبك للتطوع في الفرصة: ");

    public Task<Result> RejectApplicationAsync(int id)
        => UpdateApplicationStatusAsync(
            id,
            VolunteerOpportunityStatus.Rejected,
            VolunteerApplicationErrors.AlreadyRejected,
            "رفض طلب تطوع",
            "تم رفض طلبك للتطوع في الفرصة: ");

    public async Task<Result> SetRejectionReasonAsync(int id, RejectionReasonRequest request)
    {
        if (string.IsNullOrEmpty(request.RejectionReason))
            return Result.Failure(VolunteerApplicationErrors.EmptyRejectionReason);

        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Rejected)
            return Result.Failure(VolunteerApplicationErrors.OnlyRejectedCanUpdateReason);

        volunteerApplication.RejectionReason = request.RejectionReason;
        unitOfWork.Repository<VolunteerInOpportunity>().Update(volunteerApplication);
        await unitOfWork.CompleteAsync();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.User.FullName ?? "الجمعية غير محددة";
        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.User.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = "ايضاح سبب رفض طلب تطوع",
            Message = "تم ايضاح سبب رفض طلبك للتطوع في فرصة: " + volunteerApplication.Opportunity.Title,
        });

        return Result.Success();
    }

    public async Task<Result> CancelApplicationAsync(int opportunityId, string? volunteerId, string? volunteerName)
    {
        if (opportunityId <= 0)
            return Result.Failure(VolunteerApplicationErrors.InvalidOpportunityId);

        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var application = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId && a.VolunteerId == volunteerId);

        if (application == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        var opportunity = await unitOfWork.Repository<Opportunity>()
            .GetFirstOrDefaultAsync(o => o.Id == opportunityId);

        if (opportunity == null)
            return Result.Failure(OpportunityErrors.NotFound);

        if (application.Status != VolunteerOpportunityStatus.Pending)
            return Result.Failure(VolunteerApplicationErrors.CannotCancelNonPending);

        unitOfWork.Repository<VolunteerInOpportunity>().Delete(application);
        await unitOfWork.CompleteAsync();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);
        var charityName = charity?.User.FullName ?? "الجمعية غير محددة";

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = opportunity.CharityId,
            ReceiverName = charityName,
            SenderId = volunteerId,
            SenderName = volunteerName,
            Title = "تقديم تطوع",
            Message = $"قام {volunteerName} بإلغاء تقديمه لفرصة: {opportunity.Title}."
        });

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerId,
            ReceiverName = volunteerName,
            SenderId = opportunity.CharityId,
            SenderName = charityName,
            Title = "تقديم تطوع",
            Message = $"لقد قمت بإلغاء تقديمك لفرصة: '{opportunity.Title}' . نتمنى لك التوفيق في فرص قادمة."
        });

        return Result.Success();
    }

    public async Task<Result> RateVolunteerAsync(int id, RateVolunteerRequest request)
    {
        var rating = request.Rating;

        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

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

        await unitOfWork.CompleteAsync();

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.User.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = "تقييم مشاركة",
            Message = "تم تقييمك مشاركتك في فرصة: " + volunteerApplication.Opportunity.Title
        });

        return Result.Success();
    }

    private async Task<Result> UpdateApplicationStatusAsync(
        int id,
        VolunteerOpportunityStatus targetStatus,
        Error duplicateStatusError,
        string notificationTitle,
        string messagePrefix)
    {
        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound);

        if (volunteerApplication.Status == targetStatus)
            return Result.Failure(duplicateStatusError);

        volunteerApplication.Status = targetStatus;
        if (targetStatus == VolunteerOpportunityStatus.Approved)
            volunteerApplication.RejectionReason = null;

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.User.FullName ?? "الجمعية غير محددة";

        await unitOfWork.CompleteAsync();

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.User.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = notificationTitle,
            Message = messagePrefix + volunteerApplication.Opportunity.Title,
        });

        return Result.Success();
    }
}
