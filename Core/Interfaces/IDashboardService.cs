using Core.Contracts.Requests.Dashboard;

namespace Core.Interfaces;

public interface IDashboardService
{
    Task<Result<CharityDashboardResponse>> GetCharityDashboardAsync(string? charityId, DashboardFilterRequest filter);
    Task<Result<VolunteerDashboardResponse>> GetVolunteerDashboardAsync(string? volunteerId, DashboardFilterRequest filter);
    Task<Result<AdminDashboardResponse>> GetAdminDashboardAsync(DashboardFilterRequest filter);
}
