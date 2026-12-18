using Core.DTOs.Statistics;

using Core.DTOs.Statistics;
namespace Core.Interfaces;

public interface IStatisticsService
{
    Task<Result<TotalVolunteerHoursResponse>> GetTotalVolunteerHoursAsync();
    Task<Result<IEnumerable<CategoryPercentageResponse>>> GetCategoryHoursPercentagesAsync();
    Task<Result<IEnumerable<CategoryPercentageResponse>>> GetCategoryVolunteerCompletionPercentagesAsync();
    Task<Result<IEnumerable<VolunteerHoursPerYearResponse>>> GetVolunteerHoursPerYearAsync();
}
