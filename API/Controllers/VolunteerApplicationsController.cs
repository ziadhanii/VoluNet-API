using API.Helpers.Pagination;

namespace API.Controllers;

public class VolunteerApplicationsController(
    IMapper mapper,
    IUnitOfWork unitOfWork,
    INotificationService notificationService)
    : BaseApiController
{    /// <summary>
     /// Retrieves volunteer applications for a charity organization.
     /// </summary>
     /// <param name="status">The status of the applications to filter by (e.g., Pending, Approved, Rejected).</param>
     /// <returns>Returns a list of volunteer applications for the charity.</returns>
    [HttpGet]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult<List<VolunteerOpportunityToReturnDto>>> GetCharityApplications(
        VolunteerOpportunityStatus status)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "User not authorized.")); var repo = unitOfWork.Repository<VolunteerInOpportunity>();
        var spec = new VolunteerOpportunitySpec(charityId: userId, status: status, withoutPagination: true);

        var applications = await repo.GetAllWithSpecAsync(spec);
        // var totalCount = await repo.GetCountWithSpecAsync(spec); // لم يعد هناك حاجة للعد

        if (!applications.Any())
            return Ok(new List<VolunteerOpportunityToReturnDto>());

        var data = mapper.Map<IReadOnlyList<VolunteerOpportunityToReturnDto>>(applications);

        return Ok(data.ToList());
    }    /// <summary>
         /// Retrieves all volunteer applications submitted by the current volunteer.
         /// </summary>
         /// <param name="specParams">The specification parameters for pagination.</param>
         /// <returns>Returns a paginated list of the volunteer's applications.</returns>
    [HttpGet("my-applications")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<Pagination<OpportunityApplicationDto>>> GetVolunteerApplications(
        [FromQuery] SpecParams specParams)
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "User not authorized.")); var spec = new VolunteerOpportunitySpec(specParams, volunteerId: userId,
            status: VolunteerOpportunityStatus.Pending);
        var volunteerOpportunities = await unitOfWork.Repository<VolunteerInOpportunity>().GetAllWithSpecAsync(spec);

        if (!volunteerOpportunities.Any())
            return NotFound(new ApiResponse(404, "No applications found for the volunteer."));

        var opportunityDetails = mapper.Map<List<OpportunityApplicationDto>>(volunteerOpportunities);
        var totalCount = await unitOfWork.Repository<VolunteerInOpportunity>().GetCountWithSpecAsync(spec);

        return Ok(new Pagination<OpportunityApplicationDto>(specParams.PageIndex, specParams.PageSize, totalCount,
            opportunityDetails));
    }

    /// <summary>
    /// Allows a volunteer to apply for a specific opportunity.
    /// </summary>
    /// <param name="opportunityId">The ID of the opportunity the volunteer wants to apply for.</param>
    /// <returns>Returns a response indicating success or failure of the application.</returns>
    [HttpPost("apply/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> SubmitApplication(int opportunityId)
    {
        if (opportunityId <= 0)
            return BadRequest(new ApiResponse(400, "Invalid Opportunity ID"));

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity == null)
            return NotFound(new ApiResponse(404, "Opportunity not found"));

        if (opportunity.EndDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return BadRequest(new ApiResponse(400, "This opportunity is no longer available for applications."));

        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var existingApplication = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId && a.VolunteerId == userId);

        if (existingApplication != null)
            return BadRequest(new ApiResponse(400, "You have already applied for this opportunity."));

        var spec = new VolunteerOpportunitySpec(volunteerId: userId, opportunityId: opportunityId);
        var currentVolunteerCount = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(spec);

        if (currentVolunteerCount >= opportunity.MaxVolunteers)
            return BadRequest(new ApiResponse(400, "The opportunity is full. No more volunteers can be added."));

        var application = new VolunteerInOpportunity
        {
            OpportunityId = opportunityId,
            VolunteerId = userId,
            ApplicationDate = DateTime.UtcNow,
            Status = VolunteerOpportunityStatus.Pending
        };

        try
        {
            await unitOfWork.Repository<VolunteerInOpportunity>().AddAsync(application);
            await unitOfWork.CompleteAsync();
        }
        catch (Exception)
        {
            return StatusCode(500, new ApiResponse(500, "An error occurred while processing your request."));
        }

        var volunteerName = User.FindFirstValue("FullName");
        var charityMessage = $"قام {volunteerName} بالتقديم لفرصتك: {opportunity.Title}.";
        var volunteerMessage =
            $"لقد قدمت طلبك لفرصة: '{opportunity.Title}' . نأمل أن يتم النظر في طلبك والموافقة عليه قريبًا. شكرًا لاهتمامك ومشاركتك.";

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";
        var charityPictureUrl = charity?.PictureUrl;

        var charityNotification = new Notification
        {
            ReceiverId = opportunity.CharityId,
            ReceiverName = charityName,
            SenderId = userId,
            SenderName = volunteerName,
            Message = charityMessage,
            Title = "طلب تطوع جديد",
        };
        var volunteerNotification = new Notification
        {
            ReceiverId = userId,
            ReceiverName = volunteerName,
            SenderId = opportunity.CharityId,
            SenderName = charityName,
            SenderPictureUrl = charityPictureUrl,
            Title = "تقديم طلب تطوع",
            Message = volunteerMessage,
        };

        await notificationService.AddNotificationAsync(charityNotification);
        await notificationService.AddNotificationAsync(volunteerNotification);

        return Ok(new ApiResponse(200, "Application submitted successfully."));
    }


    /// <summary>
    /// Accepts a volunteer's application for a specific opportunity.
    /// </summary>
    /// <param name="id">The ID of the volunteer application to accept.</param>
    /// <returns>Returns a response indicating success or failure of the application acceptance.</returns>
    [HttpPut("accept/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> ApproveApplication(int id)
    {
        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return NotFound(new ApiResponse(404, "Volunteer application not found"));

        if (volunteerApplication.Status == VolunteerOpportunityStatus.Approved)
            return BadRequest(new ApiResponse(400, "This application is already approved"));

        volunteerApplication.Status = VolunteerOpportunityStatus.Approved;
        volunteerApplication.RejectionReason = null;
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";
        try
        {
            await unitOfWork.CompleteAsync();
            var notificationMessage = "تم قبول طلبك للتطوع في الفرصة: " + volunteerApplication.Opportunity.Title;
            await notificationService.AddNotificationAsync(new Notification
            {
                ReceiverId = volunteerApplication.VolunteerId,
                ReceiverName = volunteerApplication.Volunteer.FullName,
                SenderId = charity?.Id ?? string.Empty,
                SenderName = charityName,
                Title = "قبول طلب تطوع",
                Message = notificationMessage,
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new ApiResponse(500, "An error occurred while processing your request."));
        }

        return Ok(new ApiResponse(200, "Application approved successfully."));
    }

    /// <summary>
    /// Rejects a volunteer's application for a specific opportunity.
    /// </summary>
    /// <param name="id">The ID of the volunteer application to reject.</param>
    /// <returns>Returns a response indicating success or failure of the application rejection.</returns>
    [HttpPut("reject/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> RejectApplication(int id)
    {
        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return NotFound(new ApiResponse(404, "Volunteer application not found"));

        if (volunteerApplication.Status == VolunteerOpportunityStatus.Rejected)
            return BadRequest(new ApiResponse(400, "This application has already been rejected"));

        volunteerApplication.Status = VolunteerOpportunityStatus.Rejected;
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";
        try
        {
            await unitOfWork.CompleteAsync();
            var notificationMessage = "تم رفض طلبك للتطوع في الفرصة: " + volunteerApplication.Opportunity.Title;
            await notificationService.AddNotificationAsync(new Notification
            {
                ReceiverId = volunteerApplication.VolunteerId,
                ReceiverName = volunteerApplication.Volunteer.FullName,
                SenderId = charity?.Id ?? string.Empty,
                SenderName = charityName,
                Title = "رفض طلب تطوع",
                Message = notificationMessage,
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new ApiResponse(500, "An error occurred while processing your request."));
        }

        return Ok(new ApiResponse(200, "Application rejected successfully."));
    }

    /// <summary>
    /// Updates the rejection reason for a volunteer application.
    /// </summary>
    /// <param name="id">The ID of the volunteer application.</param>
    /// <param name="rejectionReason">The reason for rejecting the application.</param>
    /// <returns>Returns a response indicating whether the rejection reason was successfully updated.</returns>
    [HttpPut("rejection-reason/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> SetRejectionReason(int id, [FromBody] RejectionReasonDto rejectionReason)
    {
        if (string.IsNullOrEmpty(rejectionReason.RejectionReason))
            return BadRequest(new ApiResponse(400, "Rejection reason cannot be empty."));

        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return NotFound(new ApiResponse(404, "Volunteer opportunity not found."));

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Rejected)
            return BadRequest(new ApiResponse(400, "You can only update rejection reason for rejected opportunities."));
        volunteerApplication.RejectionReason = rejectionReason.RejectionReason;
        unitOfWork.Repository<VolunteerInOpportunity>().Update(volunteerApplication);
        await unitOfWork.CompleteAsync();
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(volunteerApplication.Opportunity.CharityId);
        var charityName = charity?.FullName ?? "الجمعية غير محددة";
        var notificationMessage = "تم ايضاح سبب رفض طلبك للتطوع في فرصة: " + volunteerApplication.Opportunity.Title;
        await notificationService.AddNotificationAsync(new Notification
        {
            ReceiverId = volunteerApplication.VolunteerId,
            ReceiverName = volunteerApplication.Volunteer.FullName,
            SenderId = charity?.Id ?? string.Empty,
            SenderName = charityName,
            Title = "ايضاح سبب رفض طلب تطوع",
            Message = notificationMessage,
        });

        return Ok(new ApiResponse(200, "Rejection reason updated successfully."));
    }

    /// <summary>
    /// Cancels a volunteer's application for a specific opportunity.
    /// </summary>
    /// <param name="opportunityId">The ID of the opportunity for which the application is being canceled.</param>
    [HttpDelete("cancel/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> CancelApplication(int opportunityId)
    {
        if (opportunityId <= 0)
            return BadRequest(new ApiResponse(400, "Invalid Opportunity ID"));

        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        try
        {
            var application = await unitOfWork.Repository<VolunteerInOpportunity>()
                .GetFirstOrDefaultAsync(a => a.OpportunityId == opportunityId && a.VolunteerId == userId);

            if (application == null)
                return NotFound(new ApiResponse(404, "Application not found for this opportunity."));

            var opportunity = await unitOfWork.Repository<Opportunity>()
                .GetFirstOrDefaultAsync(o => o.Id == opportunityId);

            if (opportunity == null)
                return NotFound(new ApiResponse(404, "Opportunity not found for this application."));

            if (application.Status != VolunteerOpportunityStatus.Pending)
                return BadRequest(new ApiResponse(400,
                    "You cannot cancel this application as it is not in a pending state."));

            unitOfWork.Repository<VolunteerInOpportunity>().Delete(application);
            await unitOfWork.CompleteAsync();

            var volunteerName = User.FindFirstValue("FullName");
            var charityMessage = $"قام {volunteerName} بإلغاء تقديمه لفرصة: {opportunity.Title}.";
            var volunteerMessage =
                $"لقد قمت بإلغاء تقديمك لفرصة: '{opportunity.Title}' . نتمنى لك التوفيق في فرص قادمة.";


            var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(opportunity.CharityId);
            var charityName = charity?.FullName ?? "الجمعية غير محددة";


            await notificationService.AddNotificationAsync(new Notification
            {
                ReceiverId = opportunity.CharityId,
                ReceiverName = charityName,
                SenderId = userId,
                SenderName = volunteerName,
                Title = "تقديم تطوع",
                Message = charityMessage
            });
            await notificationService.AddNotificationAsync(new Notification
            {
                ReceiverId = userId,
                ReceiverName = volunteerName,
                SenderId = opportunity.CharityId,
                SenderName = charityName,
                Title = "تقديم تطوع",
                Message = volunteerMessage
            });

            return Ok(new ApiResponse(200, "Application cancelled successfully."));
        }
        catch (Exception)
        {
            return StatusCode(500,
                new ApiResponse(500, "An error occurred while processing your cancellation request."));
        }
    }

    [HttpPut("rate/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> RateVolunteer(int id, [FromQuery] int rating)
    {
        if (rating is < 1 or > 5)
            return BadRequest(new ApiResponse(400, "Rating must be between 1 and 5."));

        var spec = new VolunteerOpportunitySpec(id);
        var volunteerApplication =
            await unitOfWork.Repository<VolunteerInOpportunity>().GetEntityByIdWithSpecAsync(spec);

        if (volunteerApplication == null)
            return NotFound(new ApiResponse(404, "Volunteer application not found."));

        if (volunteerApplication.Status != VolunteerOpportunityStatus.Approved)
            return BadRequest(new ApiResponse(400, "Only approved applications can be rated."));

        if (volunteerApplication.Volunteer == null || volunteerApplication.Opportunity == null)
            return BadRequest(new ApiResponse(400, "Volunteer or Opportunity data could not be retrieved."));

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
        try
        {
            await unitOfWork.CompleteAsync();

            var notificationMessage = "تم تقييمك مشاركتك في فرصة: " + volunteerApplication.Opportunity.Title;
            await notificationService.AddNotificationAsync(new Notification
            {
                ReceiverId = volunteerApplication.VolunteerId,
                ReceiverName = volunteerApplication.Volunteer.FullName,
                SenderId = charity?.Id ?? string.Empty,
                SenderName = charityName,
                Title = "تقييم مشاركة",
                Message = notificationMessage
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse(500, "An error occurred while processing your request."));
        }

        return Ok(new ApiResponse(200, "Volunteer rated successfully."));
    }
}