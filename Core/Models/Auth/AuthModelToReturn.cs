using System.Text.Json.Serialization;

namespace Core.Models.Auth;

public class AuthModelToReturn
{
    public bool IsAuthenticated { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    [JsonIgnore] public string? Message { get; set; }
    public string? Role { get; set; }
    public string? Token { get; set; }
    public DateTime? ExpiresOn { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiration { get; set; }
}