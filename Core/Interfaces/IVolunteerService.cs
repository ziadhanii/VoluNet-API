using Core.Common;
using Core.DTOs.Volunteer;

namespace Core.Interfaces;

public interface IVolunteerService
{
    Task<Result<List<VolunteerResponse>>> GetVolunteersInOpportunitiesByCharityAsync(string? charityId);
    Task<Result<List<VolunteerResponse>>> GetVolunteersInCharityByCharityAsync(string? charityId);
    Task<Result> SendNotificationOrEmailAsync(SendNotificationRequest request, string? charityId);
    Task<Result<VolunteerResponse>> GetVolunteerByIdAsync(string volunteerId, string? charityId);
    Task<Result> DeleteVolunteerAsync(string volunteerId, string? charityId);
}
