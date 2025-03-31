using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Like : BaseEntity
{
    public int PostId { get; set; }
    public Post Post { get; set; }

    public string UserId { get; set; }
    public Volunteer User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
} 