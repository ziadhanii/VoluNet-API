using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

public class VolunteerApplicationsController(
    IMapper mapper,
    IUnitOfWork unitOfWork,
    INotificationService notificationService)
    : BaseApiController
{
    /// <summary>
    /// Retrieves volunteer applications for a charity organization.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult<List<VolunteerOpportunityToReturnDto>>> GetCharityApplications(
        VolunteerOpportunityStatus status)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<List<VolunteerOpportunityToReturnDto>>(AuthErrors.Unauthorized).ToProblem();

        var repo = unitOfWork.Repository<VolunteerInOpportunity>();
        var spec = new VolunteerOpportunitySpec(charityId: userId, status: status, withoutPagination: true);

        var applications = await repo.GetAllWithSpecAsync(spec);
        if (!applications.Any())
            return Ok(new List<VolunteerOpportunityToReturnDto>());

        var data = mapper.Map<IReadOnlyList<VolunteerOpportunityToReturnDto>>(applications);
        return Ok(data.ToList());
    }

    /// <summary>
    /// Retrieves all volunteer applications submitted by the current volunteer.
    /// </summary>
    [HttpGet("my-applications")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<PaginatedList<OpportunityApplicationDto>>> GetVolunteerApplications(
        [FromQuery] SpecParams specParams)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<PaginatedList<OpportunityApplicationDto>>(AuthErrors.Unauthorized).ToProblem();

        var spec = new VolunteerOpportunitySpec(specParams, volunteerId: userId,
            status: VolunteerOpportunityStatus.Pending);
        var volunteerOpportunities = await unitOfWork.Repository<VolunteerInOpportunity>().GetAllWithSpecAsync(spec);

        if (!volunteerOpportunities.Any())
            return Result.Failure<PaginatedList<OpportunityApplicationDto>>(VolunteerApplicationErrors.NoneFound).ToProblem();

        var opportunityDetails = mapper.Map<List<OpportunityApplicationDto>>(volunteerOpportunities);
        var totalCount = await unitOfWork.Repository<VolunteerInOpportunity>().GetCountWithSpecAsync(spec);

        return Ok(new PaginatedList<OpportunityApplicationDto>(opportunityDetails, specParams.PageIndex, totalCount,
            specParams.PageSize));
    }

    /// <summary>
    /// Allows a volunteer to apply for a specific opportunity.
    /// </summary>
    [HttpPost("apply/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> SubmitApplication(int opportunityId)
    {
        if (opportunityId <= 0)
            return Result.Failure(VolunteerApplicationErrors.InvalidOpportunityId).ToProblem();

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity == null)
            return Result.Failure(OpportunityErrors.NotFound).ToProblem();

        if (opportunity.EndDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return Result.Failure(VolunteerApplicationErrors.OpportunityUnavailable).ToProblem();

        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var existingApplication = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId && a.VolunteerId == userId);

        if (existingApplication != null)
            return Result.Failure(VolunteerApplicationErrors.AlreadyApplied).ToProblem();

        var spec = new VolunteerOpportunitySpec(volunteerId: userId, opportunityId: opportunityId);
        var currentVolunteerCount = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(spec);

        if (currentVolunteerCount >= opportunity.MaxVolunteers)
            return Result.Failure(VolunteerApplicationErrors.OpportunityFull).ToProblem();

        var application = new VolunteerInOpportunity
        {
            OpportunityId = opportunityId,
            VolunteerId = userId,
            ApplicationDate = DateTime.UtcNow,
            Status = VolunteerOpportunityStatus.Pending
        };

        await unitOfWork.Repository<VolunteerInOpportunity>().AddAsync(application);
        await unitOfWork.CompleteAsync();

        var volunteerName = User.FindFirstValue("FullName");
        var charityMessage = $"قام {volunteerName} بالتقديم لفرصتك: {opportunity.Title}.";
        var volunteerMessage =
            $"لقد قدمت طلبك لفرصة: '{opportunity.Title}' . نأمل أن يتم النظر في طلبك والموافقة عليه قريبًا. شكرًا لاهتمامك ومشاركتك.";

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = opportunity.CharityId,
            ReceiverName = charityName,
            SenderId = userId,
            SenderName = volunteerName,
            Message = charityMessage,
            Title = "طلب تطوع جديد",
        });

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = userId,
            ReceiverName = volunteerName,
            SenderId = opportunity.CharityId,
            SenderName = charityName,
            SenderPictureUrl = charity?.PictureUrl,
            Title = "تقديم طلب تطوع",
            Message = volunteerMessage,
        });

        return HandleResult(Result.Success());
    }

    /// <summary>
    /// Accepts a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpPut("accept/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public Task<ActionResult> ApproveApplication(int id)
        => UpdateApplicationStatusAsync(
            id,
            VolunteerOpportunityStatus.Approved,
            VolunteerApplicationErrors.AlreadyApproved,
            "قبول طلب تطوع",
            "تم قبول طلبك للتطوع في الفرصة: ");

    /// <summary>
    /// Rejects a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpPut("reject/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public Task<ActionResult> RejectApplication(int id)
        => UpdateApplicationStatusAsync(
            id,
            VolunteerOpportunityStatus.Rejected,
            VolunteerApplicationErrors.AlreadyRejected,
            "رفض طلب تطوع",
            "تم رفض طلبك للتطوع في الفرصة: ");

    /// <summary>
    /// Updates the rejection reason for a volunteer application.
    /// </summary>
    [HttpPut("rejection-reason/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> SetRejectionReason(int id, [FromBody] RejectionReasonDto rejectionReason)
    {
        if (string.IsNullOrEmpty(rejectionReason.RejectionReason))
            return Result.Failure(VolunteerApplicationErrors.EmptyRejectionReason).ToProblem();

        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound).ToProblem();

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Rejected)
            return Result.Failure(VolunteerApplicationErrors.OnlyRejectedCanUpdateReason).ToProblem();

        volunteerApplication.RejectionReason = rejectionReason.RejectionReason;
        unitOfWork.Repository<VolunteerInOpportunity>().Update(volunteerApplication);
        await unitOfWork.CompleteAsync();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";
        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = "ايضاح سبب رفض طلب تطوع",
            Message = "تم ايضاح سبب رفض طلبك للتطوع في فرصة: " + volunteerApplication.Opportunity.Title,
        });

        return HandleResult(Result.Success());
    }

    /// <summary>
    /// Cancels a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpDelete("cancel/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> CancelApplication(int opportunityId)
    {
        if (opportunityId <= 0)
            return Result.Failure(VolunteerApplicationErrors.InvalidOpportunityId).ToProblem();

        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var application = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId && a.VolunteerId == userId);

        if (application == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound).ToProblem();

        var opportunity = await unitOfWork.Repository<Opportunity>()
            .GetFirstOrDefaultAsync(o => o.Id == opportunityId);

        if (opportunity == null)
            return Result.Failure(OpportunityErrors.NotFound).ToProblem();

        if (application.Status != VolunteerOpportunityStatus.Pending)
            return Result.Failure(VolunteerApplicationErrors.CannotCancelNonPending).ToProblem();

        unitOfWork.Repository<VolunteerInOpportunity>().Delete(application);
        await unitOfWork.CompleteAsync();

        var volunteerName = User.FindFirstValue("FullName");
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = opportunity.CharityId,
            ReceiverName = charityName,
            SenderId = userId,
            SenderName = volunteerName,
            Title = "تقديم تطوع",
            Message = $"قام {volunteerName} بإلغاء تقديمه لفرصة: {opportunity.Title}."
        });

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = userId,
            ReceiverName = volunteerName,
            SenderId = opportunity.CharityId,
            SenderName = charityName,
            Title = "تقديم تطوع",
            Message = $"لقد قمت بإلغاء تقديمك لفرصة: '{opportunity.Title}' . نتمنى لك التوفيق في فرص قادمة."
        });

        return HandleResult(Result.Success());
    }

    [HttpPut("rate/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> RateVolunteer(int id, [FromQuery] int rating)
    {
        if (rating is < 1 or > 5)
            return Result.Failure(VolunteerApplicationErrors.InvalidRating).ToProblem();

        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return Result.Failure(VolunteerApplicationErrors.NotFound).ToProblem();

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Approved)
            return Result.Failure(VolunteerApplicationErrors.OnlyApprovedCanBeRated).ToProblem();

        if (volunteerApplication.Volunteer == null || volunteerApplication.Opportunity == null)
            return Result.Failure(VolunteerApplicationErrors.MissingRelatedData).ToProblem();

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
        var charityName = charity?.FullName ?? "الجمعية غير محددة";

        await unitOfWork.CompleteAsync();

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = "تقييم مشاركة",
            Message = "تم تقييمك مشاركتك في فرصة: " + volunteerApplication.Opportunity.Title
        });

        return HandleResult(Result.Success());
    }

    private async Task<ActionResult> UpdateApplicationStatusAsync(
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
            return Result.Failure(VolunteerApplicationErrors.NotFound).ToProblem();

        if (volunteerApplication.Status == targetStatus)
            return Result.Failure(duplicateStatusError).ToProblem();

        volunteerApplication.Status = targetStatus;
        if (targetStatus == VolunteerOpportunityStatus.Approved)
            volunteerApplication.RejectionReason = null;

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";

        await unitOfWork.CompleteAsync();

        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = notificationTitle,
            Message = messagePrefix + volunteerApplication.Opportunity.Title,
        });

        return HandleResult(Result.Success());
    }
}
