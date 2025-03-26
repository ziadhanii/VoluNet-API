using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class Attendance
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public DateTime CheckInTime { get; set; }
    
    public DateTime? CheckOutTime { get; set; }
    
    [Required]
    public string VolunteerId { get; set; }
    
    [Required]
    public string CharityId { get; set; }
    
    public string? Notes { get; set; }
    
    // Navigation properties
    [ForeignKey("VolunteerId")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Volunteer Volunteer { get; set; }
    
    [ForeignKey("CharityId")]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    public Charity Charity { get; set; }
}