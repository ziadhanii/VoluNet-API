namespace Core.DTOs.Opportunity;

/// <summary>
/// Represents the details of a volunteer opportunity.
/// </summary>
public class CreateOpportunityRequest
{
    /// <summary>
    /// Gets or sets the title of the opportunity.
    /// </summary>
    /// <example>Beach Cleanup Event</example>
    public required string Title { get; set; }

    /// <summary>
    /// Gets or sets the description of the opportunity.
    /// </summary>
    /// <example>Volunteers will help clean up litter and debris on the beach to preserve marine life.</example>
    public required string Description { get; set; }

    /// <summary>
    /// Gets or sets the location of the opportunity.
    /// </summary>
    /// <example>Sunny Beach, Coastal City</example>
    public required string Location { get; set; }

    /// <summary>
    /// Gets or sets the picture associated with the opportunity.
    /// </summary>
    /// <example>Upload a picture of the event location (JPEG/PNG format).</example>
    public required IFormFile? OpportunityPicture { get; set; }

    /// <summary>
    /// Gets or sets the start date of the opportunity.
    /// </summary>
    /// <example>2024-07-15</example>
    public required DateOnly StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date of the opportunity.
    /// </summary>
    /// <example>2024-07-20</example>
    public required DateOnly EndDate { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of volunteers for the opportunity.
    /// </summary>
    /// <example>50</example>
    public required int MaxVolunteers { get; set; }

    /// <summary>
    /// Gets or sets the total number of hours required for the opportunity.
    /// </summary>
    /// <example>10</example>
    public required int TotalHours { get; set; }

    /// <summary>
    /// Gets or sets the category of the opportunity.
    /// </summary>
    /// <example>Environmental</example>
    public required CategoryTypeEnum Category { get; set; }

    /// <summary>
    /// Gets or sets the requirements for the opportunity.
    /// </summary>
    /// <example>Volunteers must bring gloves and water bottles.</example>
    public required string Requirements { get; set; }
}