namespace Core.Interfaces;

/// <summary>
/// Who is making the current request, as far as the persistence layer is
/// concerned. The audit interceptor needs the id without knowing where it came
/// from, so the web layer supplies it.
/// </summary>
public interface ICurrentUser
{
    string? UserId { get; }
}
