namespace API.Contracts.Forms;

public class UpdateDailyTaskForm
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? Hours { get; set; }
    public string? Instructions { get; set; }
    public string? Benefits { get; set; }
    public string? Location { get; set; }
    public IFormFile? TaskPicture { get; set; }

    public UpdateDailyTaskRequest ToRequest() => new()
    {
        Title = Title,
        Description = Description,
        Hours = Hours,
        Instructions = Instructions,
        Benefits = Benefits,
        Location = Location,
        TaskPicture = TaskPicture.ToImageUpload(),
    };
}
