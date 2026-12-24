using Mapster;

namespace Infrastructure.Services;

public class VolunteerService(
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    INotificationDispatcher notificationDispatcher,
    TypeAdapterConfig mapperConfig)
    : IVolunteerService
{
    public async Task<Result<List<VolunteerResponse>>> GetVolunteersInOpportunitiesByCharityAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<VolunteerResponse>>(AuthErrors.Unauthorized);

        var volunteers = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetListAsync(new VolunteersInOpportunitiesByCharitySpecification(charityId, mapperConfig));

        if (volunteers.Count == 0)
            return Result.Failure<List<VolunteerResponse>>(VolunteerErrors.NoneFound);

        return Result.Success(volunteers);
    }

    public async Task<Result<List<VolunteerResponse>>> GetVolunteersInCharityByCharityAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<List<VolunteerResponse>>(AuthErrors.Unauthorized);

        var volunteers = await unitOfWork.Repository<VolunteerInCharity>()
            .GetListAsync(new VolunteersInCharitySpecification(charityId, mapperConfig));

        if (volunteers.Count == 0)
            return Result.Failure<List<VolunteerResponse>>(VolunteerErrors.NoneFound);

        return Result.Success(volunteers);
    }

    public async Task<Result> SendNotificationOrEmailAsync(SendNotificationRequest request, string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure(AuthErrors.Unauthorized);

        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerWithUserByIdSpecification(request.VolunteerId));

        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound);

        switch (request.Type)
        {
            case NotifyType.Notification:
                await notificationDispatcher.DispatchAsync(new NotificationEvent(
                    volunteer.Id,
                    request.Title,
                    request.Message,
                    SenderId: charityId,
                    ReceiverName: volunteer.User?.FullName));

                return Result.Success();

            case NotifyType.Email:
                var sent = await emailService.SendEmailAsync(volunteer.User?.Email ?? string.Empty, request.Title,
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

        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetSingleAsync(new VolunteerByIdQuerySpecification(volunteerId, mapperConfig));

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

        var volunteer = await unitOfWork.Repository<Volunteer>()
            .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(volunteerId));

        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound);

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            unitOfWork.Repository<VolunteerInOpportunity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInOpportunity>()
                    .GetAllWithSpecAsync(new VolunteerInOpportunityByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerInCharity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInCharity>()
                    .GetAllWithSpecAsync(new VolunteerInCharityByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<Notification>().RemoveRange(
                await unitOfWork.Repository<Notification>()
                    .GetAllWithSpecAsync(new NotificationsByReceiverSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerDailyTask>().RemoveRange(
                await unitOfWork.Repository<VolunteerDailyTask>()
                    .GetAllWithSpecAsync(new VolunteerDailyTasksByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<Volunteer>().Delete(volunteer);

            await unitOfWork.CompleteAsync();
        });

        return Result.Success();
    }

    private async Task<bool> IsVolunteerAssociatedWithCharityAsync(string volunteerId, string charityId)
    {
        var membership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetCountWithSpecAsync(new MembershipByVolunteerAndCharitySpecification(volunteerId, charityId));

        if (membership > 0)
            return true;

        var application = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetCountWithSpecAsync(new VolunteerInOpportunityByCharitySpecification(volunteerId, charityId));

        return application > 0;
    }
}
