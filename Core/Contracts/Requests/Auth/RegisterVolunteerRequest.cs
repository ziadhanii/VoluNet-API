namespace Core.Contracts.Requests.Auth;

public class RegisterVolunteerRequest
{
    
    
    
    public required string DisplayName { get; set; }

    public required string Email { get; set; }

    public required string Password { get; set; }

    public required string ConfirmPassword { get; set; }

    public required string PhoneNumber { get; set; }

    public required Governorate Governorate { get; set; }

    public bool HasAcceptedTerms { get; set; }
}
