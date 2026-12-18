namespace Core.Interfaces;

/// <summary>
/// How many hours a volunteer is credited for one attendance. It is a rule, not a
/// formula buried in a service, so changing the rule means a new implementation of
/// this interface and nothing else.
/// </summary>
public interface IVolunteerHoursCalculator
{
    decimal Calculate(DateTime checkInTime, DateTime? checkOutTime, decimal? hoursConfirmedByCharity);
}
