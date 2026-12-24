namespace Infrastructure.Services;

public class ConfirmedHoursCalculator : IVolunteerHoursCalculator
{
    public decimal Calculate(DateTime checkInTime, DateTime? checkOutTime, decimal? hoursConfirmedByCharity)
    {
        if (hoursConfirmedByCharity is > 0)
            return hoursConfirmedByCharity.Value;

        if (checkOutTime is null)
            return 0;

        var duration = checkOutTime.Value - checkInTime;

        return duration <= TimeSpan.Zero ? 0 : Math.Floor((decimal)duration.TotalHours);
    }
}
