namespace Core.Contracts.Requests.DailyTask;

public record UpdateDailyTaskRequest
{
    
    
    
    
    public string? Title { get; set; }

    
    
    
    
    public string? Description { get; set; }

    
    
    
    
    public int? Hours { get; set; }

    
    
    
    
    public string? Instructions { get; set; }

    
    
    
    
    public string? Benefits { get; set; }

    
    
    
    
    public string? Location { get; set; }

    
    
    
    
    public ImageUpload? TaskPicture { get; set; }
}
