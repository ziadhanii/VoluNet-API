using Core.Common;
using Core.DTOs.Volunteer;
using Core.Errors;
using Core.Interfaces;
using Infrastructure.Data;
using Mapster;
using MapsterMapper;

namespace Infrastructure.Services;

public class VolunteerService(
    Taw3nyContext context,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    INotificationService notificationService,
    TypeAdapterConfig mapperConfig)
    : IVolunteerService
{
    public async Task<Result<List<VolunteerResponse>>> GetVolunteersInOpportunitiesByCharityAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<VolunteerResponse>>(AuthErrors.Unauthorized);

        var volunteers = await context.VolunteersInOpportunities
            .Where(v => v.Opportunity.CharityId == charityId)
            .Select(v => v.Volunteer)
            .Distinct()
            .ProjectToType<VolunteerResponse>(mapperConfig)
            .ToListAsync();

        if (volunteers.Count == 0)
            return Result.Failure<List<VolunteerResponse>>(VolunteerErrors.NoneFound);

        return Result.Success(volunteers);
    }

    public async Task<Result<List<VolunteerResponse>>> GetVolunteersInCharityByCharityAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<VolunteerResponse>>(AuthErrors.Unauthorized);

        var volunteers = await context.VolunteerInCharities
            .Where(v => v.CharityId == charityId)
            .Select(v => v.Volunteer)
            .ProjectToType<VolunteerResponse>(mapperConfig)
            .ToListAsync();

        if (volunteers.Count == 0)
            return Result.Failure<List<VolunteerResponse>>(VolunteerErrors.NoneFound);

        return Result.Success(volunteers);
    }

    public async Task<Result> SendNotificationOrEmailAsync(SendNotificationRequest request, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized);

        var volunteer = await context.Volunteers
            .FirstOrDefaultAsync(v => v.Id == request.VolunteerId);

        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound);

        switch (request.Type)
        {
            case NotifyType.Notification:
                await notificationService.AddNotificationAsync(new Notification
                {
                    SenderId = charityId,
                    ReceiverId = volunteer.Id,
                    ReceiverName = volunteer.User.FullName,
                    Title = request.Title,
                    Message = request.Message,
                    CreatedAt = DateTime.UtcNow
                });

                return Result.Success();

            case NotifyType.Email:
                var sent = await emailService.SendEmailAsync(volunteer.User.Email ?? string.Empty, request.Title,
                    request.Message);
                return sent.IsFailure ? Result.Failure(sent.Error) : Result.Success();

            default:
                return Result.Failure(NotificationErrors.InvalidType);
        }
    }

    public async Task<Result<VolunteerResponse>> GetVolunteerByIdAsync(string volunteerId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<VolunteerResponse>(AuthErrors.Unauthorized);

        if (!await IsVolunteerAssociatedWithCharityAsync(volunteerId, charityId))
            return Result.Failure<VolunteerResponse>(VolunteerErrors.NotAssociatedWithCharity);

        var volunteer = await context.Volunteers
            .Where(v => v.Id == volunteerId)
            .ProjectToType<VolunteerResponse>(mapperConfig)
            .FirstOrDefaultAsync();

        if (volunteer == null)
            return Result.Failure<VolunteerResponse>(VolunteerErrors.NotFound);

        return Result.Success(volunteer);
    }

    public async Task<Result> DeleteVolunteerAsync(string volunteerId, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized);

        if (!await IsVolunteerAssociatedWithCharityAsync(volunteerId, charityId))
            return Result.Failure(VolunteerErrors.NotAssociatedWithCharity);

        var volunteer = await context.Volunteers.FindAsync(volunteerId);
        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound);

        context.VolunteersInOpportunities.RemoveRange(
            context.VolunteersInOpportunities.Where(vo => vo.VolunteerId == volunteerId));
        context.VolunteerInCharities.RemoveRange(
            context.VolunteerInCharities.Where(vc => vc.VolunteerId == volunteerId));
        context.Notifications.RemoveRange(
            context.Notifications.Where(n => n.ReceiverId == volunteerId));
        context.VolunteerDailyTasks.RemoveRange(
            context.VolunteerDailyTasks.Where(vdt => vdt.VolunteerId == volunteerId));

        context.Volunteers.Remove(volunteer);
        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    private async Task<bool> IsVolunteerAssociatedWithCharityAsync(string volunteerId, string charityId)
        => await context.VolunteerInCharities
               .AnyAsync(v => v.VolunteerId == volunteerId && v.CharityId == charityId)
           || await context.VolunteersInOpportunities
               .AnyAsync(v => v.VolunteerId == volunteerId && v.Opportunity.CharityId == charityId);
}
