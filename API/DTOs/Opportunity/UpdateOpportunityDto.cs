namespace API.DTOs.Opportunity;

/// <summary>
/// Represents the details required to update a volunteer opportunity.
/// </summary>
public class UpdateOpportunityDto
{
    /// <summary>
    /// Gets or sets the title of the opportunity.
    /// </summary>
    /// <example>Beach Cleanup Event - Updated</example>
    [MaxLength(100, ErrorMessage = "Title can't exceed 100 characters.")]
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the description of the opportunity.
    /// </summary>
    /// <example>Updated description for the event to include new activities.</example>
    [MaxLength(1000, ErrorMessage = "Description can't exceed 1000 characters.")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the location of the opportunity.
    /// </summary>
    /// <example>Central Park, New York</example>
    [MaxLength(200, ErrorMessage = "Location can't exceed 200 characters.")]
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the picture associated with the opportunity.
    /// </summary>
    /// <example>Upload an updated image of the event location.</example>
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile? OpportunityPicture { get; set; }

    /// <summary>
    /// Gets or sets the start date of the opportunity.
    /// </summary>
    /// <example>2024-08-01</example>
    [DataType(DataType.Date, ErrorMessage = "Start date must be a valid date.")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date of the opportunity.
    /// </summary>
    /// <example>2024-08-10</example>
    [DataType(DataType.Date, ErrorMessage = "End date must be a valid date.")]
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
    [Range(1, int.MaxValue, ErrorMessage = "MaxVolunteers must be greater than zero.")]
    public int? MaxVolunteers { get; set; }

    /// <summary>
    /// Gets or sets the total number of hours required for the opportunity.
    /// </summary>
    /// <example>15</example>
    [Range(1, int.MaxValue, ErrorMessage = "TotalHours must be greater than zero.")]
    public int? TotalHours { get; set; }

    /// <summary>
    /// Gets or sets the requirements for the opportunity.
    /// </summary>
    /// <example>Volunteers need to bring their own cleaning supplies.</example>
    [MaxLength(500, ErrorMessage = "Requirements can't exceed 500 characters.")]
    public string? Requirements { get; set; }
}