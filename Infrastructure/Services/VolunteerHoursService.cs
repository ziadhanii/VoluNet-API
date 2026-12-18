using Core.Common;
using Core.DTOs.Volunteer;
using Core.Errors;
using Core.Interfaces;
using MapsterMapper;

namespace Infrastructure.Services;

public class VolunteerHoursService(IUnitOfWork unitOfWork, IMapper mapper) : IVolunteerHoursService
{
    public async Task<Result<List<VolunteerHoursResponse>>> GetHonorBoardAsync(int topCount)
    {
        if (topCount <= 0)
            return Result.Failure<List<VolunteerHoursResponse>>(VolunteerHoursErrors.InvalidTopCount);

        var spec = new TopVolunteersSpecification(topCount);
        var topVolunteers = await unitOfWork.Repository<Volunteer>().GetAllWithSpecAsync(spec);

        if (topVolunteers == null || topVolunteers.Count == 0)
            return Result.Failure<List<VolunteerHoursResponse>>(VolunteerHoursErrors.NotFound);

        return Result.Success(mapper.Map<List<VolunteerHoursResponse>>(topVolunteers));
    }

    public async Task<Result<VolunteerHoursResponse>> GetVolunteerHoursByUserIdAsync(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<VolunteerHoursResponse>(VolunteerHoursErrors.InvalidUserId);

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(userId);
        if (volunteer == null)
            return Result.Failure<VolunteerHoursResponse>(VolunteerErrors.NotFound);

        return Result.Success(mapper.Map<VolunteerHoursResponse>(volunteer));
    }

    public async Task<Result<VolunteerHoursResponse>> GetMyVolunteerHoursAsync(string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<VolunteerHoursResponse>(AuthErrors.Unauthorized);

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer == null)
            return Result.Failure<VolunteerHoursResponse>(VolunteerErrors.NotFound);

        return Result.Success(mapper.Map<VolunteerHoursResponse>(volunteer));
    }
}
