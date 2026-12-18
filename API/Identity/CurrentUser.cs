namespace API.Identity;

/// <summary>
/// The id the JWT carries, or null for an anonymous request such as registration.
/// </summary>
public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public string? UserId => httpContextAccessor.HttpContext?.User?.FindFirst("uid")?.Value;
}
