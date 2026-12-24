namespace Core.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IGenericRepository<T> Repository<T>() where T : class;
    Task<int> CompleteAsync();
    Task ExecuteInTransactionAsync(Func<Task> operation);
}