using System.Data;

namespace template.application.Abstractions.Persistence;

public interface IDbSession
{
    IDbConnection Connection { get; }
    IDbTransaction? Transaction { get; }

    // For nested transactions, this is the depth of the current transaction stack
    int TxDepth { get; }

    Task EnsureOpenAsync(CancellationToken ct);
    Task<IDbTransaction> BeginTransactionAsync(
        IsolationLevel level = IsolationLevel.ReadCommitted,
        CancellationToken ct = default);

    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);

    // Helpers
    Task InTransactionAsync(Func<CancellationToken, Task> action, IsolationLevel level = IsolationLevel.ReadCommitted, CancellationToken ct = default);
    Task<T> InTransactionAsync<T>(Func<CancellationToken, Task<T>> func, IsolationLevel level = IsolationLevel.ReadCommitted, CancellationToken ct = default);

}
