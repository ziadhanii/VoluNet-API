namespace API.DTOs.DailyTask;

/// <summary>
/// DTO for creating a new daily task.
/// </summary>
public class CreateDailyTaskDto
{
    /// <summary>
    /// Title of the task.
    /// </summary>
    /// <example>Clean the local park</example>
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; }

    /// <summary>
    /// Description of the task.
    /// </summary>
    /// <example>Volunteers will clean up litter and debris in the community park.</example>
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string Description { get; set; }

    /// <summary>
    /// Number of hours required to complete the task.
    /// </summary>
    /// <example>3</example>
    [Required(ErrorMessage = "Hours are required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Hours must be greater than zero.")]
    public int Hours { get; set; }

    /// <summary>
    /// Optional instructions for completing the task.
    /// </summary>
    /// <example>Please bring gloves, trash bags, and wear comfortable clothes.</example>
    [StringLength(1000, ErrorMessage = "Instructions cannot exceed 1000 characters.")]
    public string? Instructions { get; set; } = string.Empty;

    /// <summary>
    /// Benefits or rewards for completing the task.
    /// </summary>
    /// <example>Certificate of participation and snacks will be provided.</example>
    [StringLength(500, ErrorMessage = "Benefits cannot exceed 500 characters.")]
    public string? Benefits { get; set; } = string.Empty;

    /// <summary>
    /// Location where the task will take place.
    /// </summary>
    /// <example>Community Park, Main Street, Downtown</example>
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
    public string? Location { get; set; } = string.Empty;

    /// <summary>
    /// Picture associated with the task, if any.
    /// </summary>
    /// <example>Upload a JPEG or PNG image file of the task location.</example>
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile? TaskPicture { get; set; }
}