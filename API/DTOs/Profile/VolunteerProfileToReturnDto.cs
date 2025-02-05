namespace API.DTOs.Profile;

public class VolunteerProfileToReturnDto
{
    public string Id { get; set; }
    public string? FullName { get; set; } = string.Empty;
    public string? UserName { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Description { get; set; }
    public string? PictureUrl { get; set; }
}