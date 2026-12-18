using Core.DTOs.Admin;
using Core.Errors;
using Core.Notifications;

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

        // Deleting through the identity layer is a soft delete in this application:
        // the row stays, the flag goes up, and the global filter hides the account.
        var deleted = await userManager.DeleteAsync(user);
        if (!deleted.Succeeded)
            return Result.Failure(new Error("Admin.SuspendFailed", "The account could not be suspended.", 500));

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            userId,
            "إيقاف الحساب",
            $"تم إيقاف حسابك. السبب: {reason}"));

        return Result.Success();
    }
}
