namespace Core.Abstractions.Errors;

public static class StatisticsErrors
{
    public static readonly Error NoVolunteers = new("Statistics.NoVolunteers", "No volunteers found.", 404);
    public static readonly Error NoOpportunities = new("Statistics.NoOpportunities", "No opportunities found.", 404);
    public static readonly Error NoVolunteerHoursData = new("Statistics.NoVolunteerHoursData", "No volunteer hours data found.", 404);
}
