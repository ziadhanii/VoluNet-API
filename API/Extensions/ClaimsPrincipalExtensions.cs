using System.Security.Claims;

namespace API.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Retrieves the user ID from the user's claims.
    /// </summary>
    /// <param name="user">The current user's claims principal.</param>
    /// <returns>The user ID if found; otherwise, null.</returns>
    public static string GetId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimsKeys.UserId);


    /// <summary>
    /// Retrieves the user's email from the user's claims.
    /// </summary>
    /// <param name="user">The current user's claims principal.</param>
    /// <returns>The user's email if found; otherwise, null.</returns>
    public static string GetEmail(this ClaimsPrincipal user) => user.FindFirstValue(ClaimsKeys.UserEmail);

    public static string GetUserId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}