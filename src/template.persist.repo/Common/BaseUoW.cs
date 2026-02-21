using template.application.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using Npgsql;
using System.Data;

namespace template.persist.repo.Common;

public abstract class BaseUoW<TSelf> : IDbSession, IAsyncDisposable
    where TSelf : class
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly ILogger<TSelf> _log;


    private NpgsqlConnection? _conn;
    private NpgsqlTransaction? _tx;
    private int _txDepth;
    private bool _rollbackRequested;

    protected BaseUoW(NpgsqlDataSource dataSource, ILogger<TSelf> log)
    {
        _dataSource = dataSource;
        _log = log;
        SessionId = Guid.NewGuid();
    }

    protected Guid SessionId { get; }

    public IDbConnection Connection => _conn ?? throw new InvalidOperationException("Connection not opened. Call EnsureOpenAsync().");
    public IDbTransaction? Transaction => _tx;
    public int TxDepth => _txDepth;

    public async Task EnsureOpenAsync(CancellationToken ct = default)
    {
        if (_conn is { State: ConnectionState.Open }) return;
        _conn = await _dataSource.OpenConnectionAsync(ct).ConfigureAwait(false);
        _log.LogDebug("Opened Npgsql connection Session={SessionId}, PID={Pid}, DB={Db}",
            SessionId, _conn.ProcessID, _conn.Database);
    }

    public async Task<IDbTransaction> BeginTransactionAsync(
        IsolationLevel level = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
    {
        await EnsureOpenAsync(ct).ConfigureAwait(false);

        if (_tx is null)
        {
            _tx = await _conn!.BeginTransactionAsync(level, ct).ConfigureAwait(false);
            Interlocked.Exchange(ref _txDepth, 1);
            _rollbackRequested = false;
            _log.LogDebug("Began transaction (outer). Level={Level}", level);
        }
        else
        {
            var newDepth = Interlocked.Increment(ref _txDepth);
            _log.LogDebug("Joined ambient transaction (depth={Depth})", newDepth);
        }
        return _tx;
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_tx is null) return;

        if (_txDepth > 1)
        {
            _txDepth--;
            _log.LogDebug("Deferred commit to outer scope (depth now {Depth}).", _txDepth);
            return;
        }

        try
        {
            if (_rollbackRequested)
            {
                await _tx.RollbackAsync(ct).ConfigureAwait(false);
                _log.LogWarning("Rolled back because inner scope requested rollback.");
            }
            else
            {
                await _tx.CommitAsync(ct).ConfigureAwait(false);
                _log.LogDebug("Committed transaction (outer).");
            }
        }
        finally
        {
            await DisposeTransactionAsync().ConfigureAwait(false);
        }
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_tx is null) return;

        if (_txDepth > 1)
        {
            _rollbackRequested = true;
            _txDepth--;
            _log.LogWarning("Marked for rollback by outer scope (depth now {Depth}).", _txDepth);
            return;
        }

        try
        {
            await _tx.RollbackAsync(ct).ConfigureAwait(false);
            _log.LogWarning("Rolled back transaction (outer).");
        }
        finally
        {
            await DisposeTransactionAsync().ConfigureAwait(false);
        }
    }

    public async Task InTransactionAsync(
        Func<CancellationToken, Task> action,
        IsolationLevel level = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
    {
        var outer = _tx is null;
        if (outer) await BeginTransactionAsync(level, ct).ConfigureAwait(false);

        try
        {
            await action(ct).ConfigureAwait(false);
            if (outer) await CommitAsync(ct).ConfigureAwait(false);
        }
        catch
        {
            if (outer) await RollbackAsync(ct).ConfigureAwait(false);
            throw;
        }
    }

    public async Task<T> InTransactionAsync<T>(
        Func<CancellationToken, Task<T>> func,
        IsolationLevel level = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
    {
        var outer = _tx is null;
        if (outer) await BeginTransactionAsync(level, ct).ConfigureAwait(false);

        try
        {
            var result = await func(ct).ConfigureAwait(false);
            if (outer) await CommitAsync(ct).ConfigureAwait(false);
            return result;
        }
        catch
        {
            if (outer) await RollbackAsync(ct).ConfigureAwait(false);
            throw;
        }
    }

    private async Task DisposeTransactionAsync()
    {
        try { await (_tx?.DisposeAsync() ?? ValueTask.CompletedTask); }
        finally
        {
            _tx = null;
            _txDepth = 0;
            _rollbackRequested = false;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeTransactionAsync().ConfigureAwait(false);

        if (_conn is not null)
        {
            try
            {
                await _conn.CloseAsync().ConfigureAwait(false);
                await _conn.DisposeAsync().ConfigureAwait(false);
                _log.LogDebug("Closed Npgsql connection Session={SessionId}", SessionId);
            }
            finally
            {
                _conn = null;
            }
        }
    }

    // Checks to see if the repository is already cached, and if not, creates it using the provided
    // factory function, in tandem with current uow instance.
    protected static TRepo GetRepo<TRepo, TUow>(ref TRepo? cache, Func<TUow, TRepo> factory, TUow uow)
        where TRepo : class
    {
        return cache ??= factory(uow);
    }
}