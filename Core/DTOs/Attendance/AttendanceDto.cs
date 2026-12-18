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

    // Verification: a scan alone is pending, and only the charity's confirmation
    // makes the attendance count.
    public int? OpportunityId { get; set; }
    public string Verification { get; set; } = string.Empty;
    public decimal? ConfirmedHours { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? RejectionReason { get; set; }
}
