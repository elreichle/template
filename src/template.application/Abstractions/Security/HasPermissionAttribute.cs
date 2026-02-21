namespace template.application.Abstractions.Security;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class HasPermissionAttribute(string permission) : Attribute
{
    public string Permission { get; } = permission;
}