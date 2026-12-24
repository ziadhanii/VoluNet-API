namespace Infrastructure.Services;

public class AccountDeletionService(
    UserManager<AppUser> accountManager,
    IUnitOfWork unitOfWork,
    IImageService imageService) : IAccountDeletionService
{
    public async Task<Result> DeleteAccountAsync(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        var roles = await accountManager.GetRolesAsync(user);

        if (roles.Contains(Roles.Volunteer))
        {
            await DeleteVolunteerRelatedDataAsync(user.Id);

            var volunteer = await unitOfWork.Repository<Volunteer>()
                .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(user.Id));

            if (volunteer != null)
                unitOfWork.Repository<Volunteer>().Delete(volunteer);
        }
        else if (roles.Contains(Roles.Charity))
        {
            await DeleteCharityRelatedDataAsync(user.Id);

            var charity = await unitOfWork.Repository<Charity>()
                .GetEntityByIdWithSpecAsync(new CharityByIdSpecification(user.Id));

            if (charity != null)
                unitOfWork.Repository<Charity>().Delete(charity);
        }

        await accountManager.DeleteAsync(user);

        return Result.Success();
    }

    private async Task DeleteVolunteerRelatedDataAsync(string volunteerId)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            unitOfWork.Repository<Notification>().RemoveRange(
                await unitOfWork.Repository<Notification>()
                    .GetAllWithSpecAsync(new NotificationsByReceiverSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerDailyTask>().RemoveRange(
                await unitOfWork.Repository<VolunteerDailyTask>()
                    .GetAllWithSpecAsync(new VolunteerDailyTasksByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerReward>().RemoveRange(
                await unitOfWork.Repository<VolunteerReward>()
                    .GetAllWithSpecAsync(new VolunteerRewardsByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerInCharity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInCharity>()
                    .GetAllWithSpecAsync(new VolunteerInCharityByVolunteerSpecification(volunteerId)));

            unitOfWork.Repository<VolunteerInOpportunity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInOpportunity>()
                    .GetAllWithSpecAsync(new VolunteerInOpportunityByVolunteerSpecification(volunteerId)));

            var attendances = await unitOfWork.Repository<Attendance>()
                .GetAllWithSpecAsync(new AttendancesWithProofsByVolunteerSpecification(volunteerId));

            foreach (var proof in attendances.SelectMany(attendance => attendance.Proofs))
                await imageService.DeleteAsync(proof.ImageUrl);

            unitOfWork.Repository<Attendance>().RemoveRange(attendances);

            await unitOfWork.CompleteAsync();
        });
    }

    private async Task DeleteCharityRelatedDataAsync(string charityId)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            unitOfWork.Repository<Notification>().RemoveRange(
                await unitOfWork.Repository<Notification>()
                    .GetAllWithSpecAsync(new NotificationsBySenderSpecification(charityId)));

            var opportunities = await unitOfWork.Repository<Opportunity>()
                .GetAllWithSpecAsync(new OpportunitiesByCharitySpecification(charityId));

            foreach (var opportunity in opportunities)
            {
                unitOfWork.Repository<VolunteerInOpportunity>().RemoveRange(
                    await unitOfWork.Repository<VolunteerInOpportunity>()
                        .GetAllWithSpecAsync(
                            new VolunteerInOpportunityByOpportunitySpecification(opportunity.Id)));
            }

            unitOfWork.Repository<Opportunity>().RemoveRange(opportunities);

            unitOfWork.Repository<VolunteerInCharity>().RemoveRange(
                await unitOfWork.Repository<VolunteerInCharity>()
                    .GetAllWithSpecAsync(new VolunteerInCharityByCharitySpecification(charityId)));

            unitOfWork.Repository<Attendance>().RemoveRange(
                await unitOfWork.Repository<Attendance>()
                    .GetAllWithSpecAsync(new AttendancesByCharitySpecification(charityId)));

            await unitOfWork.CompleteAsync();
        });
    }
}
