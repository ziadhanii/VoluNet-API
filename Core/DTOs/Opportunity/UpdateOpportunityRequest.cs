namespace Core.DTOs.Opportunity;

/// <summary>
/// Represents the details required to update a volunteer opportunity.
/// </summary>
public class UpdateOpportunityRequest
{
    /// <summary>
    /// Gets or sets the title of the opportunity.
    /// </summary>
    /// <example>Beach Cleanup Event - Updated</example>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the description of the opportunity.
    /// </summary>
    /// <example>Updated description for the event to include new activities.</example>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the location of the opportunity.
    /// </summary>
    /// <example>Central Park, New York</example>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the picture associated with the opportunity.
    /// </summary>
    /// <example>Upload an updated image of the event location.</example>
    public IFormFile? OpportunityPicture { get; set; }

    /// <summary>
    /// Gets or sets the start date of the opportunity.
    /// </summary>
    /// <example>2024-08-01</example>
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date of the opportunity.
    /// </summary>
    /// <example>2024-08-10</example>
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// Gets or sets the category of the opportunity.
    /// </summary>
    /// <example>Health</example>
    public CategoryTypeEnum? Category { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of volunteers for the opportunity.
    /// </summary>
    /// <example>100</example>
    public int? MaxVolunteers { get; set; }

    /// <summary>
    /// Gets or sets the total number of hours required for the opportunity.
    /// </summary>
    /// <example>15</example>
    public int? TotalHours { get; set; }

    /// <summary>
    /// Gets or sets the requirements for the opportunity.
    /// </summary>
    /// <example>Volunteers need to bring their own cleaning supplies.</example>
    public string? Requirements { get; set; }
}