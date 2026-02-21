using template.application.Abstractions;
using template.application.Abstractions.Security;
using template.infrastructure.Security;
using template.infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace template.infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, WebUserContext>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        return services;
    }
}