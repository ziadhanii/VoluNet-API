namespace Core.DTOs.Auth;

/// <summary>
/// Everything a volunteer has to supply to open an account. The rest of a
/// volunteer profile is filled in afterwards through the profile endpoint.
/// </summary>
public class RegisterVolunteerRequest
{
    /// <summary>
    /// The name the volunteer is shown by.
    /// </summary>
    public required string DisplayName { get; set; }

    public required string Email { get; set; }

    public required string Password { get; set; }

    public required string ConfirmPassword { get; set; }

    public required string PhoneNumber { get; set; }

    public bool HasAcceptedTerms { get; set; }
}
