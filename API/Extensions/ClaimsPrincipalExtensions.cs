
namespace API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string? GetEmail(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue("Email");

    public static string? GetId(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("uid");

    public static string? GetUserId(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("uid");

    public static string? GetVolunteerEmail(this ClaimsPrincipal user)
        => user.Identity?.IsAuthenticated == true && user.IsInRole(Roles.Volunteer) ? user.GetEmail() : null;

    public static string ToAuthorizedSecretMessage(this ClaimsPrincipal user)
        => $"Hello, {user.FindFirstValue("FullName")} with u-id {user.FindFirstValue("uid")} . " +
           "You are authorized to view this secret!";
}
