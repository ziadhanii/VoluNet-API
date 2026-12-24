
namespace Core.Contracts.Responses.Attendance;

public class AttendanceResponse
{
    public int Id { get; set; }
    
    public DateTime CheckInTime { get; set; }
    
    public DateTime? CheckOutTime { get; set; }
    
    public string VolunteerId { get; set; }
    
    public string VolunteerName { get; set; }
    
    public string CharityId { get; set; }
    
    public string CharityName { get; set; }
    
    public string Notes { get; set; }
    
    
    public TimeSpan? Duration { get; set; }
    public bool IsActive { get; set; }
    public string Status { get; set; }

    
    
    public int? OpportunityId { get; set; }
    public string Verification { get; set; } = string.Empty;
    public decimal? ConfirmedHours { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? RejectionReason { get; set; }
    public List<string> ProofImageUrls { get; set; } = new();
}
