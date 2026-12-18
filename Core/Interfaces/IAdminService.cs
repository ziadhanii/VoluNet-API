using Core.DTOs.Admin;

namespace Core.Interfaces;

/// <summary>
/// The platform's own controls: see who is on it, suspend or remove an account,
/// and take down an opportunity. Everything here needs the Admin role at the door.
/// </summary>
public interface IAdminService
{
    Task<Result<List<AdminAccountResponse>>> GetCharitiesAsync();
    Task<Result<List<AdminAccountResponse>>> GetVolunteersAsync();
    Task<Result> SuspendCharityAsync(string charityId, string reason);
    Task<Result> SuspendVolunteerAsync(string volunteerId, string reason);
    Task<Result> RemoveOpportunityAsync(int opportunityId, string reason);
}
