namespace Core.DTOs.Opportunity;

/// <summary>
/// DTO for filtering opportunities by charity name.
/// </summary>
public class OpportunitiesByCharityNameRequest
{
    /// <summary>
    /// Gets or sets the charity name used to filter opportunities.
    /// </summary>
    /// <example>رسالة</example>
    public required string CharityName { get; set; }
}