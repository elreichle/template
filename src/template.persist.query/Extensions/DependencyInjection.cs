using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace template.persist.query.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddQueryPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services;
    }
}