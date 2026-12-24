namespace API.Extensions;

public static class RefreshTokenCookieExtensions
{
    private const string CookieName = "refreshToken";

    public static IActionResult WithRefreshTokenCookie(this ControllerBase controller, Result<AuthResponse> result)
    {
        if (result.IsFailure)
            return result.ToProblem();

        var authResponse = result.Value!;

        if (authResponse.RefreshToken != null)
            controller.Response.Cookies.Append(CookieName, authResponse.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Expires = authResponse.RefreshTokenExpiration
            });

        return new OkObjectResult(authResponse);
    }
}
