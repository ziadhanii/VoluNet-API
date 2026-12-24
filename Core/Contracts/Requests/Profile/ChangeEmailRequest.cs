namespace Core.Contracts.Requests.Profile;

public class ChangeEmailRequest
{
    public required string NewEmail { get; set; }
    public required string Password { get; set; }
}
