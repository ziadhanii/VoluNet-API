namespace Core.Contracts.Requests.DailyTask;

public record CreateDailyTaskRequest
{
    
    
    
    
    public string Title { get; set; }

    
    
    
    
    public string Description { get; set; }

    
    
    
    
    public int Hours { get; set; }

    
    
    
    
    public string? Instructions { get; set; } = string.Empty;

    
    
    
    
    public string? Benefits { get; set; } = string.Empty;

    
    
    
    
    public string? Location { get; set; } = string.Empty;

    
    
    
    
    public ImageUpload? TaskPicture { get; set; }
}