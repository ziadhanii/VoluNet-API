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
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(100, ErrorMessage = "Title can't exceed 100 characters.")]
    public required string Title { get; set; }

    /// <summary>
    /// Gets or sets the description of the opportunity.
    /// </summary>
    /// <example>Volunteers will help clean up litter and debris on the beach to preserve marine life.</example>
    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(1000, ErrorMessage = "Description can't exceed 1000 characters.")]
    public required string Description { get; set; }

    /// <summary>
    /// Gets or sets the location of the opportunity.
    /// </summary>
    /// <example>Sunny Beach, Coastal City</example>
    [Required(ErrorMessage = "Location is required.")]
    [MaxLength(200, ErrorMessage = "Location can't exceed 200 characters.")]
    public required string Location { get; set; }

    /// <summary>
    /// Gets or sets the picture associated with the opportunity.
    /// </summary>
    /// <example>Upload a picture of the event location (JPEG/PNG format).</example>
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [Required(ErrorMessage = "Picture is required.")]
    public required IFormFile? OpportunityPicture { get; set; }

    /// <summary>
    /// Gets or sets the start date of the opportunity.
    /// </summary>
    /// <example>2024-07-15</example>
    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date, ErrorMessage = "Start date must be a valid date.")]
    public required DateOnly StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date of the opportunity.
    /// </summary>
    /// <example>2024-07-20</example>
    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date, ErrorMessage = "End date must be a valid date.")]
    public required DateOnly EndDate { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of volunteers for the opportunity.
    /// </summary>
    /// <example>50</example>
    [Required(ErrorMessage = "Max Volunteers is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "MaxVolunteers must be greater than zero.")]
    public required int MaxVolunteers { get; set; }

    /// <summary>
    /// Gets or sets the total number of hours required for the opportunity.
    /// </summary>
    /// <example>10</example>
    [Range(1, int.MaxValue, ErrorMessage = "TotalHours must be greater than zero.")]
    [Required(ErrorMessage = "Total Hours is required.")]
    public required int TotalHours { get; set; }

    /// <summary>
    /// Gets or sets the category of the opportunity.
    /// </summary>
    /// <example>Environmental</example>
    [Required(ErrorMessage = "Category is required.")]
    public required CategoryTypeEnum Category { get; set; }

    /// <summary>
    /// Gets or sets the requirements for the opportunity.
    /// </summary>
    /// <example>Volunteers must bring gloves and water bottles.</example>
    [MaxLength(500, ErrorMessage = "Requirements can't exceed 500 characters.")]
    [Required(ErrorMessage = "Requirements is required.")]
    public required string Requirements { get; set; }
}