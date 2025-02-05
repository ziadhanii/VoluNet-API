namespace API.DTOs.DailyTask;

/// <summary>
/// DTO for updating an existing daily task.
/// </summary>
public class UpdateDailyTaskDto
{
    /// <summary>
    /// Updated title of the task.
    /// </summary>
    /// <example>Organize Event Materials</example>
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string? Title { get; set; }

    /// <summary>
    /// Updated description of the task.
    /// </summary>
    /// <example>Prepare and organize all necessary materials for the event.</example>
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    /// <summary>
    /// Updated number of hours required to complete the task.
    /// </summary>
    /// <example>3</example>
    [Range(1, int.MaxValue, ErrorMessage = "Hours must be greater than zero.")]
    public int? Hours { get; set; }

    /// <summary>
    /// Updated instructions for completing the task.
    /// </summary>
    /// <example>Gather materials from storage and arrange them at the venue.</example>
    [StringLength(1000, ErrorMessage = "Instructions cannot exceed 1000 characters.")]
    public string? Instructions { get; set; } = string.Empty;

    /// <summary>
    /// Updated benefits or rewards for completing the task.
    /// </summary>
    /// <example>Free event access and lunch.</example>
    [StringLength(500, ErrorMessage = "Benefits cannot exceed 500 characters.")]
    public string? Benefits { get; set; } = string.Empty;

    /// <summary>
    /// Updated location where the task will take place.
    /// </summary>
    /// <example>Community Hall, Downtown</example>
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
    public string? Location { get; set; } = string.Empty;

    /// <summary>
    /// Updated picture associated with the task, if any.
    /// </summary>
    /// <example>Upload an updated image of the task.</example>
    [AllowedExtensions(FileSettings.AllowedExtensions)]
    [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
    public IFormFile? TaskPicture { get; set; }
}
