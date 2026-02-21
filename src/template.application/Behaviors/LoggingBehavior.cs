using MediatR;
using Microsoft.Extensions.Logging;

namespace template.application.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(ILogger<TRequest> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        logger.LogInformation("Starting request {RequestName}", typeof(TRequest).Name);

        try
        {
            var response = await next();
            logger.LogInformation("Completed request {RequestName}", typeof(TRequest).Name);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Request {RequestName} failed", typeof(TRequest).Name);
            throw;
        }

        logger.LogInformation("Completed request {RequestName}", typeof(TRequest).Name);
    }
}