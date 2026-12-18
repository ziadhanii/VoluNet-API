namespace Infrastructure.Services;

/// <summary>
/// The rule as it stands today: the charity's confirmed hours win when it gave
/// them; otherwise the time between the two scans counts, rounded down to whole
/// hours, so a partial hour never inflates a volunteer's record. An attendance
/// without a departure scan is worth nothing.
/// </summary>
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
