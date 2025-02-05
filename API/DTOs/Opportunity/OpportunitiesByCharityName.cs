namespace API.DTOs.Opportunity;

/// <summary>
/// DTO for filtering opportunities by charity name.
/// </summary>
public class OpportunitiesByCharityName
{
    /// <summary>
    /// Gets or sets the charity name used to filter opportunities.
    /// </summary>
    /// <example>رسالة</example>
    [Required(ErrorMessage = "CharityName is required")]
    public required string CharityName { get; set; }
}