namespace Core.DTOs.DailyTask;

/// <summary>
/// DTO for creating a new daily task.
/// </summary>
public record CreateDailyTaskRequest
{
    /// <summary>
    /// Title of the task.
    /// </summary>
    /// <example>Clean the local park</example>
    public string Title { get; set; }

    /// <summary>
    /// Description of the task.
    /// </summary>
    /// <example>Volunteers will clean up litter and debris in the community park.</example>
    public string Description { get; set; }

    /// <summary>
    /// Number of hours required to complete the task.
    /// </summary>
    /// <example>3</example>
    public int Hours { get; set; }

    /// <summary>
    /// Optional instructions for completing the task.
    /// </summary>
    /// <example>Please bring gloves, trash bags, and wear comfortable clothes.</example>
    public string? Instructions { get; set; } = string.Empty;

    /// <summary>
    /// Benefits or rewards for completing the task.
    /// </summary>
    /// <example>Certificate of participation and snacks will be provided.</example>
    public string? Benefits { get; set; } = string.Empty;

    /// <summary>
    /// Location where the task will take place.
    /// </summary>
    /// <example>Community Park, Main Street, Downtown</example>
    public string? Location { get; set; } = string.Empty;

    /// <summary>
    /// Picture associated with the task, if any.
    /// </summary>
    /// <example>Upload a JPEG or PNG image file of the task location.</example>
    public IFormFile? TaskPicture { get; set; }
}