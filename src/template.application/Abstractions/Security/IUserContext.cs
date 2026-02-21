namespace template.application.Abstractions.Security;

public interface IUserContext
{
    bool IsAuthenticated { get; }
    IEnumerable<string> Permissions { get; }
}