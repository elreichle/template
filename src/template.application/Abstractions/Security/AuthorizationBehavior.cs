using template.application.Abstractions.Security;
using MediatR;

namespace template.application.Behaviors;

public class AuthorizationBehavior<TRequest, TResponse>(IUserContext userContext)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var requiredPermissions = request.GetType()
            .GetCustomAttributes(typeof(HasPermissionAttribute), true)
            .Cast<HasPermissionAttribute>()
            .Select(x => x.Permission)
            .ToList();

        if (requiredPermissions.Count != 0)
        {
            if (!userContext.IsAuthenticated)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var userPermissions = userContext.Permissions.ToHashSet();

            if (!requiredPermissions.All(p => userPermissions.Contains(p)))
                throw new UnauthorizedAccessException("Missing required permissions.");
        }

        return await next();
    }
}