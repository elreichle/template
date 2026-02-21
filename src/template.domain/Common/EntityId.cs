namespace template.domain.Common;

public abstract record EntityId(Guid Value)
{
    public override string ToString() => Value.ToString();
}
