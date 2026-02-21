using template.application.Abstractions.Persistence;
using template.persist.repo.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Polly;
using Polly.Retry;

namespace template.persist.repo.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddWritePersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        // 1. Register Npgsql DataSource
        services.AddNpgsqlDataSource(connectionString!);

        // 2. Register Options
        services.Configure<DbOptions>(configuration.GetSection("DatabaseOptions"));

        // 3. Register Modern Polly Resilience Pipeline
        services.AddResiliencePipeline("db-retry", builder =>
        {
            builder.AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<NpgsqlException>(ex => ex.IsTransient),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(1)
            });
        });

        // 4. Register Unit of Work
        services.AddScoped<IUoW, UoW>();
        services.AddScoped<IDbSession>(sp => (IDbSession)sp.GetRequiredService<IUoW>());

        return services;
    }
}