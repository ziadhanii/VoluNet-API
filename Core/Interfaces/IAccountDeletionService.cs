namespace Core.Interfaces;

public interface IAccountDeletionService
{
    Task<Result> DeleteAccountAsync(string? email);
}
