namespace Core.DTOs.DailyTask;

/// <summary>
/// DTO for updating an existing daily task.
/// </summary>
public record UpdateDailyTaskRequest
{
    /// <summary>
    /// Updated title of the task.
    /// </summary>
    /// <example>Organize Event Materials</example>
    public string? Title { get; set; }

    /// <summary>
    /// Updated description of the task.
    /// </summary>
    /// <example>Prepare and organize all necessary materials for the event.</example>
    public string? Description { get; set; }

    /// <summary>
    /// Updated number of hours required to complete the task.
    /// </summary>
    /// <example>3</example>
    public int? Hours { get; set; }

    /// <summary>
    /// Updated instructions for completing the task.
    /// </summary>
    /// <example>Gather materials from storage and arrange them at the venue.</example>
    public string? Instructions { get; set; }

    /// <summary>
    /// Updated benefits or rewards for completing the task.
    /// </summary>
    /// <example>Free event access and lunch.</example>
    public string? Benefits { get; set; }

    /// <summary>
    /// Updated location where the task will take place.
    /// </summary>
    /// <example>Community Hall, Downtown</example>
    public string? Location { get; set; }

    /// <summary>
    /// Updated picture associated with the task, if any.
    /// </summary>
    /// <example>Upload an updated image of the task.</example>
    public IFormFile? TaskPicture { get; set; }
}
