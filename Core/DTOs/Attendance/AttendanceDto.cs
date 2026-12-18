using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Attendance;

public class AttendanceDto
{
    public int Id { get; set; }
    
    public DateTime CheckInTime { get; set; }
    
    public DateTime? CheckOutTime { get; set; }
    
    public string VolunteerId { get; set; }
    
    public string VolunteerName { get; set; }
    
    public string CharityId { get; set; }
    
    public string CharityName { get; set; }
    
    public string Notes { get; set; }
    
    // Additional properties
    public TimeSpan? Duration { get; set; }
    public bool IsActive { get; set; }
    public string Status { get; set; }
}
