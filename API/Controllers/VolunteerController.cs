using System.Linq.Expressions;
using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

[Authorize(Roles = Roles.Charity)]
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
public class VolunteerController(Taw3nyContext context, IEmailService emailService) : BaseApiController
{
    private static readonly Expression<Func<Volunteer, VolunteerDTO>> ProjectToVolunteerDto = v => new VolunteerDTO
    {
        Id = v.Id,
        FullName = v.FullName,
        PictureUrl = v.PictureUrl ?? string.Empty,
        Email = v.Email ?? string.Empty,
        PhoneNumber = v.PhoneNumber ?? string.Empty,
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
    };

    /// <summary>
    /// Retrieves a list of volunteers participating in opportunities created by the charity.
    /// </summary>
    [HttpGet("opportunities")]
    public async Task<IActionResult> GetVolunteersInOpportunitiesByCharity()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var volunteers = await context.VolunteersInOpportunities
            .Where(v => v.Opportunity.CharityId == charityId)
            .Select(v => v.Volunteer)
            .Select(ProjectToVolunteerDto)
            .GroupBy(v => v.Id)
            .Select(g => g.First())
            .ToListAsync();

        if (volunteers.Count == 0)
            return Result.Failure(VolunteerErrors.NoneFound).ToProblem();

        return Ok(volunteers);
    }

    /// <summary>
    /// Retrieves a list of volunteers directly associated with the charity.
    /// </summary>
    [HttpGet("charities")]
    public async Task<IActionResult> GetVolunteersInCharityByCharity()
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var volunteers = await context.VolunteerInCharities
            .Where(v => v.CharityId == charityId)
            .Select(v => v.Volunteer)
            .Select(ProjectToVolunteerDto)
            .ToListAsync();

        if (volunteers.Count == 0)
            return Result.Failure(VolunteerErrors.NoneFound).ToProblem();

        return Ok(volunteers);
    }

    /// <summary>
    /// Sends a notification or an email to a volunteer.
    /// </summary>
    [HttpPost("notify")]
    public async Task<IActionResult> SendNotificationOrEmail([FromForm] NotificationRequest request)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var volunteer = await context.Volunteers
            .FirstOrDefaultAsync(v => v.Id == request.VolunteerId);

        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound).ToProblem();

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
                return HandleResult(Result.Success());

            case NotifyType.Email:
                await emailService.SendEmailAsync(volunteer.Email ?? string.Empty, request.Title, request.Message);
                return HandleResult(Result.Success());

            default:
                return Result.Failure(VolunteerErrors.InvalidNotificationType).ToProblem();
        }
    }

    /// <summary>
    /// Retrieves detailed information about a specific volunteer by ID.
    /// </summary>
    [HttpGet("{volunteerId}")]
    public async Task<IActionResult> GetVolunteerById(string volunteerId)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        if (!await IsVolunteerAssociatedWithCharityAsync(volunteerId, charityId))
            return Result.Failure(VolunteerErrors.NotAssociatedWithCharity).ToProblem();

        var volunteer = await context.Volunteers
            .Where(v => v.Id == volunteerId)
            .Select(ProjectToVolunteerDto)
            .FirstOrDefaultAsync();

        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound).ToProblem();

        return Ok(volunteer);
    }

    [HttpDelete("{volunteerId}")]
    public async Task<IActionResult> DeleteVolunteer(string volunteerId)
    {
        var charityId = User.GetId();
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        if (!await IsVolunteerAssociatedWithCharityAsync(volunteerId, charityId))
            return Result.Failure(VolunteerErrors.NotAssociatedWithCharity).ToProblem();

        var volunteer = await context.Volunteers.FindAsync(volunteerId);
        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound).ToProblem();

        context.VolunteersInOpportunities.RemoveRange(
            context.VolunteersInOpportunities.Where(vo => vo.VolunteerId == volunteerId));
        context.VolunteerInCharities.RemoveRange(
            context.VolunteerInCharities.Where(vc => vc.VolunteerId == volunteerId));
        context.Notifications.RemoveRange(
            context.Notifications.Where(n => n.ReceiverId == volunteerId));
        context.VolunteerDailyTasks.RemoveRange(
            context.VolunteerDailyTasks.Where(vdt => vdt.VolunteerId == volunteerId));

        context.Volunteers.Remove(volunteer);
        await context.SaveChangesAsync();

        return HandleResult(Result.Success());
    }

    private async Task<bool> IsVolunteerAssociatedWithCharityAsync(string volunteerId, string charityId)
    {
        return await context.VolunteerInCharities
                   .AnyAsync(v => v.VolunteerId == volunteerId && v.CharityId == charityId)
               || await context.VolunteersInOpportunities
                   .AnyAsync(v => v.VolunteerId == volunteerId && v.Opportunity.CharityId == charityId);
    }
}

/// <summary>
/// Request model for sending a notification or email.
/// </summary>
public class NotificationRequest
{
    public string VolunteerId { get; set; } = string.Empty;
    public NotifyType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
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
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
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
