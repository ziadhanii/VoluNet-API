namespace API.Contracts.Forms;

public class CreateDailyTaskForm
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int Hours { get; set; }
    public string? Instructions { get; set; }= string.Empty;
    public string? Benefits { get; set; }= string.Empty;
    public string? Location { get; set; }= string.Empty;
    public IFormFile? TaskPicture { get; set; }

    public CreateDailyTaskRequest ToRequest() => new()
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
