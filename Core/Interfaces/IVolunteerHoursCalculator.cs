namespace Core.Interfaces;

public interface IVolunteerHoursCalculator
{
    decimal Calculate(DateTime checkInTime, DateTime? checkOutTime, decimal? hoursConfirmedByCharity);
}
