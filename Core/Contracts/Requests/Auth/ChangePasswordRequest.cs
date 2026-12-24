namespace Core.Contracts.Requests.Auth;

public record ChangePasswordRequest
{
    
    
    
    public string CurrentPassword { get; set; }

    
    
    
    public string NewPassword { get; set; }

    
    
    
    public string ConfirmPassword { get; set; }
}