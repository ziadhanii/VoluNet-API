namespace API.Controllers;

[Authorize(Roles = Roles.Charity)]
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
public class VolunteerController(VoluNetContext context, IEmailService emailService) : BaseApiController
{
    /// <summary>
    /// Retrieves a list of volunteers participating in opportunities created by the charity.
    /// </summary>
    /// <returns>A list of volunteers associated with opportunities.</returns>
    /// <response code="200">Returns the list of volunteers.</response>
    /// <response code="401">User is not authorized.</response>
    /// <response code="404">No volunteers found.</response>
    [HttpGet("opportunities")]
    public async Task<IActionResult> GetVolunteersInOpportunitiesByCharity()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var volunteers = await context.VolunteersInOpportunities
            .Where(v => v.Opportunity.CharityId == charityId)
            .Include(v => v.Volunteer)
            .Select(v => new VolunteerDTO
            {
                Id = v.Volunteer.Id,
                FullName = v.Volunteer.FullName,
                PictureUrl = v.Volunteer.PictureUrl,
                Email = v.Volunteer.Email,
                PhoneNumber = v.Volunteer.PhoneNumber,
                VolunteerHours = v.Volunteer.TotalVolunteerHours,
                TotalVolunteerHours = v.Volunteer.TotalVolunteerHours,
                HoursForOpportunities = v.Volunteer.HoursForOpportunities,
                HoursForDailyTasks = v.Volunteer.HoursForDailyTasks,
                TotalYearsOfExperienceInVolunteering = v.Volunteer.TotalYearsOfExperienceInVolunteering,
                DateOfBirth = v.Volunteer.DateOfBirth,
                Age = v.Volunteer.Age,
                Gender = v.Volunteer.Gender,
                Governorate = v.Volunteer.Governorate,
                City = v.Volunteer.City,
                Bio = v.Volunteer.Bio,
                FacebookProfile = v.Volunteer.FacebookProfile,
                WhatsAppNumber = v.Volunteer.WhatsAppNumber,
                Education = v.Volunteer.Education,
                AvailableVolunteeringHours = v.Volunteer.AvailableVolunteeringHours,
                Interests = v.Volunteer.Interests,
                Skills = v.Volunteer.Skills,
            })
            .GroupBy(v => v.Id)
            .Select(g => g.First())
            .ToListAsync();

        if (!volunteers.Any())
            return NotFound(new ApiResponse(404, "No volunteers found"));

        return Ok(volunteers);
    }

    /// <summary>
    /// Retrieves a list of volunteers directly associated with the charity.
    /// </summary>
    /// <returns>A list of volunteers.</returns>
    /// <response code="200">Returns the list of volunteers.</response>
    /// <response code="401">User is not authorized.</response>
    /// <response code="404">No volunteers found.</response>
    [HttpGet("charities")]
    public async Task<IActionResult> GetVolunteersInCharityByCharity()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var volunteers = await context.VolunteerInCharities
            .Where(v => v.CharityId == charityId)
            .Include(v => v.Volunteer)
            .Select(v => new VolunteerDTO
            {
                Id = v.Volunteer.Id,
                FullName = v.Volunteer.FullName,
                PictureUrl = v.Volunteer.PictureUrl,
                Email = v.Volunteer.Email,
                PhoneNumber = v.Volunteer.PhoneNumber,
                VolunteerHours = v.Volunteer.TotalVolunteerHours,
                TotalVolunteerHours = v.Volunteer.TotalVolunteerHours,
                HoursForOpportunities = v.Volunteer.HoursForOpportunities,
                HoursForDailyTasks = v.Volunteer.HoursForDailyTasks,
                TotalYearsOfExperienceInVolunteering = v.Volunteer.TotalYearsOfExperienceInVolunteering,
                DateOfBirth = v.Volunteer.DateOfBirth,
                Age = v.Volunteer.Age,
                Gender = v.Volunteer.Gender,
                Governorate = v.Volunteer.Governorate,
                City = v.Volunteer.City,
                Bio = v.Volunteer.Bio,
                FacebookProfile = v.Volunteer.FacebookProfile,
                WhatsAppNumber = v.Volunteer.WhatsAppNumber,
                Education = v.Volunteer.Education,
                AvailableVolunteeringHours = v.Volunteer.AvailableVolunteeringHours,
                Interests = v.Volunteer.Interests,
                Skills = v.Volunteer.Skills,
            })
            .ToListAsync();

        if (volunteers == null || volunteers.Count == 0)
            return NotFound(new ApiResponse(404, "No volunteers found"));

        return Ok(volunteers);
    }

    /// <summary>
    /// Sends a notification or an email to a volunteer.
    /// </summary>
    /// <param name="request">The notification request details.</param>
    /// <returns>Status of the notification request.</returns>
    /// <response code="200">Notification sent successfully.</response>
    /// <response code="401">User is not authorized.</response>
    /// <response code="404">Volunteer not found.</response>
    /// <response code="400">Invalid notification type.</response>
    [HttpPost("notify")]
    public async Task<IActionResult> SendNotificationOrEmail([FromForm] NotificationRequest request)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var volunteer = await context.Volunteers
            .Where(v => v.Id == request.VolunteerId)
            .FirstOrDefaultAsync();

        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer not found"));

        switch (request.Type)
        {
            case NotifyType.Notification:
                var notification = new Notification
                {
                    ReceiverId = volunteer.Id,
                    SenderName = request.Title,
                    Message = request.Message,
                    CreatedAt = DateTime.UtcNow
                };

                context.Notifications.Add(notification);
                await context.SaveChangesAsync();

                return Ok(new ApiResponse(200, "Notification sent successfully"));

            case NotifyType.Email:
                await emailService.SendEmailAsync(volunteer.Email, request.Title, request.Message);
                return Ok(new ApiResponse(200, "Email sent successfully"));

            default:
                return BadRequest(new ApiResponse(400, "Invalid notification type"));
        }
    }


    /// <summary>
    /// Retrieves detailed information about a specific volunteer by ID.
    /// </summary>
    /// <param name="id">The ID of the volunteer.</param>
    /// <returns>Volunteer details.</returns>
    /// <response code="200">Returns the volunteer details.</response>
    /// <response code="401">User is not authorized.</response>
    /// <response code="404">Volunteer not found.</response>
    [HttpGet("{volunteerId}")]
    public async Task<IActionResult> GetVolunteerById(string volunteerId)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var isDirectVolunteer = await context.VolunteerInCharities
            .AnyAsync(v => v.VolunteerId == volunteerId && v.CharityId == charityId);

        var isVolunteerInOpportunity = await context.VolunteersInOpportunities
            .AnyAsync(v => v.VolunteerId == volunteerId && v.Opportunity.CharityId == charityId);

        if (!isDirectVolunteer && !isVolunteerInOpportunity)
            return BadRequest(new ApiResponse(400, "Volunteer is not associated with the charity"));

        var volunteer = await context.Volunteers
            .Where(v => v.Id == volunteerId)
            .Select(v => new VolunteerDTO
            {
                Id = v.Id,
                FullName = v.FullName,
                PictureUrl = v.PictureUrl,
                Email = v.Email,
                PhoneNumber = v.PhoneNumber,
                VolunteerHours = v.TotalVolunteerHours,
                TotalVolunteerHours = v.TotalVolunteerHours,
                HoursForOpportunities = v.HoursForOpportunities,
                HoursForDailyTasks = v.HoursForDailyTasks,
                TotalYearsOfExperienceInVolunteering = v.TotalYearsOfExperienceInVolunteering,
                DateOfBirth = v.DateOfBirth,
                Age = v.Age,
                Gender = v.Gender,
                Governorate = v.Governorate,
                City = v.City,
                Bio = v.Bio,
                FacebookProfile = v.FacebookProfile,
                WhatsAppNumber = v.WhatsAppNumber,
                Education = v.Education,
                AvailableVolunteeringHours = v.AvailableVolunteeringHours,
                Interests = v.Interests,
                Skills = v.Skills,
            })
            .FirstOrDefaultAsync();

        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer not found"));

        return Ok(volunteer);
    }


    [HttpDelete("{volunteerId}")]
    public async Task<IActionResult> DeleteVolunteer(string volunteerId)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var isDirectVolunteer = await context.VolunteerInCharities
            .AnyAsync(v => v.VolunteerId == volunteerId && v.CharityId == charityId);

        var isVolunteerInOpportunity = await context.VolunteersInOpportunities
            .AnyAsync(v => v.VolunteerId == volunteerId && v.Opportunity.CharityId == charityId);

        if (!isDirectVolunteer && !isVolunteerInOpportunity)
            return BadRequest(new ApiResponse(400, "Volunteer is not associated with the charity"));

        var volunteer = await context.Volunteers.FindAsync(volunteerId);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer not found"));

        var relatedOpportunities = context.VolunteersInOpportunities
            .Where(vo => vo.VolunteerId == volunteerId);
        context.VolunteersInOpportunities.RemoveRange(relatedOpportunities);
        
        var relatedEntries = context.VolunteerInCharities
            .Where(vc => vc.VolunteerId == volunteerId);
        context.VolunteerInCharities.RemoveRange(relatedEntries);
        
        var relatedNotifications = context.Notifications
            .Where(n => n.ReceiverId == volunteerId);
        context.Notifications.RemoveRange(relatedNotifications);
        
        var relatedDailyTasks = context.VolunteerDailyTasks
            .Where(vdt => vdt.VolunteerId == volunteerId);
        context.VolunteerDailyTasks.RemoveRange(relatedDailyTasks);
        
        
        
        context.Volunteers.Remove(volunteer);

        await context.SaveChangesAsync();

        return Ok(new ApiResponse(200, "Volunteer deleted successfully"));
    }
}

/// <summary>
/// Request model for sending a notification or email.
/// </summary>
public class NotificationRequest
{
    /// <summary>
    /// The ID of the volunteer to notify.
    /// </summary>
    public string VolunteerId { get; set; }

    /// <summary>
    /// The type of notification (Email or Notification).
    /// </summary>
    public NotifyType Type { get; set; }

    /// <summary>
    /// The title of the notification or email.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// The message content of the notification or email.
    /// </summary>
    public string Message { get; set; }
}

/// <summary>
/// Enumeration representing notification types.
/// </summary>
public enum NotifyType
{
    Notification,
    Email
}

/// <summary>
/// Data transfer object for volunteers.
/// </summary>
public class VolunteerDTO
{
    public string Id { get; set; }
    public string FullName { get; set; }
    public string PictureUrl { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public int VolunteerHours { get; set; }
    public int? TotalVolunteerHours { get; set; }
    public int? HoursForOpportunities { get; set; }
    public int? HoursForDailyTasks { get; set; }
    public int? TotalYearsOfExperienceInVolunteering { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int Age { get; set; }
    public GenderType? Gender { get; set; }
    public Governorate Governorate { get; set; }
    public string? City { get; set; }
    public string? Bio { get; set; }
    public string? FacebookProfile { get; set; }
    public string? WhatsAppNumber { get; set; }
    public EducationType? Education { get; set; }
    public int? AvailableVolunteeringHours { get; set; }
    public List<InterestType>? Interests { get; set; }
    public List<SkillType>? Skills { get; set; }

    public double TrustScore { get; set; }
}