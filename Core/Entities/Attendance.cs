using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Auth;

namespace Core.Entities;

public class Attendance : BaseEntity
{
    [Required]
    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    [Required]
    public string VolunteerId { get; set; } = string.Empty;

    [Required]
    public string CharityId { get; set; } = string.Empty;

    public string? Notes { get; set; }

    [ForeignKey(nameof(VolunteerId))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Volunteer Volunteer { get; set; } = null!;

    [ForeignKey(nameof(CharityId))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Charity Charity { get; set; } = null!;
}
