using template.application.Abstractions.Persistence;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Registry;
using System.Data;

namespace template.persist.repo.Common;

internal abstract class BaseRepo
{
    #region "Log Delegates (CA1848 Fix)"
    // Pre-compiling the log delegate avoids boxing and string parsing at runtime.
    private static readonly Action<ILogger, string, string[], Exception?> LogSqlInternal =
        LoggerMessage.Define<string, string[]>(
            LogLevel.Debug,
            new EventId(1, nameof(LogSql)),
            "Dapper Execute: {Sql} | Params: {ParamKeys}");
    #endregion

    #region "Repo Infra"
    protected readonly IDbSession Session;
    protected readonly ILogger _log;
    protected readonly DbOptions _opts;
    protected readonly ResiliencePipeline _retry;

    protected BaseRepo(
        IDbSession session,
        ILogger logger,
        IOptions<DbOptions> opts,
        ResiliencePipelineProvider<string> pipelineProvider)
    {
        Session = session;
        _log = logger;
        _opts = opts.Value;
        _retry = pipelineProvider.GetPipeline("db-retry");
    }
    #endregion

    #region "Execution Operations"
    protected Task<int> ExecuteAsync(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.ExecuteAsync(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T> ExecuteScalarAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);

            var result = await Session.Connection.ExecuteScalarAsync<T>(cmd).ConfigureAwait(false);

            if (result is null)
            {
                throw new InvalidOperationException(
                    $"ExecuteScalarAsync expected a non-null result of type '{typeof(T).Name}', but the database returned NULL.");
            }

            return result;
        }, ct).AsTask();
    #endregion

    #region "Query Operations"
    protected Task<IEnumerable<T>> QueryAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QueryAsync<T>(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T> QuerySingleAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QuerySingleAsync<T>(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T?> QuerySingleOrDefaultAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QuerySingleOrDefaultAsync<T>(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T> QueryFirstAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QueryFirstAsync<T>(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T?> QueryFirstOrDefaultAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QueryFirstOrDefaultAsync<T>(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T?> ReadScalarAsync<T>(
        string sql, object? args = null, CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);

            return await Session.Connection.ExecuteScalarAsync<T>(cmd).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<IEnumerable<TReturn>> QueryAsync<T1, T2, TReturn>(
        string sql,
        Func<T1, T2, TReturn> map,
        object? args = null,
        string splitOn = "Id",
        CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QueryAsync(cmd, map, splitOn: splitOn).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<IEnumerable<TReturn>> QueryAsync<T1, T2, T3, TReturn>(
        string sql,
        Func<T1, T2, T3, TReturn> map,
        object? args = null,
        string splitOn = "Id",
        CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);
            return await Session.Connection.QueryAsync(cmd, map, splitOn: splitOn).ConfigureAwait(false);
        }, ct).AsTask();

    protected Task<T> QueryMultipleAsync<T>(
        string sql,
        object? args,
        Func<SqlMapper.GridReader, Task<T>> readerHandler,
        CancellationToken ct = default)
        => _retry.ExecuteAsync(async token =>
        {
            await Session.EnsureOpenAsync(token).ConfigureAwait(false);
            LogSql(sql, args);
            var cmd = new CommandDefinition(
                sql, args, Session.Transaction,
                commandTimeout: _opts.CommandTimeoutSeconds,
                cancellationToken: token);

            using var grid = await Session.Connection.QueryMultipleAsync(cmd).ConfigureAwait(false);
            return await readerHandler(grid).ConfigureAwait(false);
        }, ct).AsTask();
    #endregion

    #region "Helpers"

    /// <summary>
    /// Executes an action within a transaction. 
    /// Delegation to the Session ensures nested transaction logic (txDepth) is respected.
    /// </summary>
    protected Task InTransactionAsync(
        Func<CancellationToken, Task> action,
        IsolationLevel level = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
        => Session.InTransactionAsync(action, level, ct);

    /// <summary>
    /// Executes a function within a transaction and returns a result.
    /// </summary>
    protected Task<T> InTransactionAsync<T>(
        Func<CancellationToken, Task<T>> func,
        IsolationLevel level = IsolationLevel.ReadCommitted,
        CancellationToken ct = default)
        => Session.InTransactionAsync(func, level, ct);


    protected void LogSql(string sql, object? args)
    {
        if (_log.IsEnabled(LogLevel.Debug))
        {
            var keys = args is null
                ? Array.Empty<string>()
                : args.GetType().GetProperties().Select(p => p.Name).ToArray();

            LogSqlInternal(_log, sql, keys, null);
        }
    }
    #endregion
}