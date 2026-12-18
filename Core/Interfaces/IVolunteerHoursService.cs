using Core.Common;
using Core.DTOs.Volunteer;

namespace Core.Interfaces;

public interface IVolunteerHoursService
{
    Task<Result<List<VolunteerHoursResponse>>> GetHonorBoardAsync(int topCount);
    Task<Result<VolunteerHoursResponse>> GetVolunteerHoursByUserIdAsync(string userId);
    Task<Result<VolunteerHoursResponse>> GetMyVolunteerHoursAsync(string? volunteerId);
}
