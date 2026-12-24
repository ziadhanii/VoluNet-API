namespace Core.Interfaces;

public interface ITokenService
{
    Task<AuthResponse> IssueAsync(AppUser account);

    Task<Result<AuthResponse>> RefreshAsync(string? token);

    Task<Result> RevokeAsync(string? token);
}
