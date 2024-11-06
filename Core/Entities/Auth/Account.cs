using Core.Models.Auth;
using Microsoft.AspNetCore.Identity;

namespace Core.Entities;

public class Account : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? PictureImageUrl { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public bool HasAcceptedTerms { get; set; } = false;
    public List<RefreshToken>? RefreshTokens { get; set; }

}