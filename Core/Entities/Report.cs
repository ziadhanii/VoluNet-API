using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Report : BaseEntity
{
    [Required]
    [MaxLength(500)]
    public string Reason { get; set; }

    public string? Resolution { get; set; }
    public bool IsResolved { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; }

    public string ReporterId { get; set; }
    public Volunteer Reporter { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
} 