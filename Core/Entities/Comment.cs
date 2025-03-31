using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Comment : BaseEntity
{
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }

    public int PostId { get; set; }
    public Post Post { get; set; }

    public string AuthorId { get; set; }
    public Volunteer Author { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
} 