namespace Core.DTOs.Statistics;

public class VolunteerHoursPerYearResponse
{
    /// <summary>
    /// Gets or sets the year of the volunteer data.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Gets or sets the total volunteer hours for the given year.
    /// </summary>
    public int TotalVolunteerHours { get; set; }
}