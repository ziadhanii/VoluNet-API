using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class DailyTask : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int Hours { get; set; }
    public string? Instructions { get; set; } = string.Empty;
    public string? Benefits { get; set; } = string.Empty;
    public string? Location { get; set; } = string.Empty;

    public string? PictureUrl { get; set; } = string.Empty;

    public bool IsCompleted { get; set; } = false;

    [ForeignKey("Volunteer")] public string? VolunteerId { get; set; }

    public Volunteer Volunteer { get; set; }
}