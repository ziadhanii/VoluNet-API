namespace API.DTOs.DailyTask;

public class DailyTaskToReturnDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Hours { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
}