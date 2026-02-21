using template.application.Abstractions.Security;
using Microsoft.AspNetCore.Http;

namespace template.infrastructure.Security;

public sealed class WebUserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public bool IsAuthenticated =>
        httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public IEnumerable<string> Permissions =>
        httpContextAccessor.HttpContext?.User.FindAll("permissions").Select(c => c.Value) ?? [];
}